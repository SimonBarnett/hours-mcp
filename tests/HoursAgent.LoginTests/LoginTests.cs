using System.Diagnostics;
using System.Text.RegularExpressions;
using Xunit;

namespace HoursAgent.LoginTests;

public class LoginTests
{
    [Fact]
    public void Every_weights_mcp_url_is_loaded()
    {
        const string models = """
            {"agents":[{"agent":"Hours","mcps":{"hours-mcp":true,"ask-mcp":false},"mcpInfo":{"hours-mcp":{"url":"https://hours-mcp.ntsa.uk/mcp"},"ask-mcp":{"url":"https://ask-mcp.ntsa.uk/mcp"},"plan-mcp":{"url":"https://plan-mcp.ntsa.uk/mcp"}}}]}
            """;
        var weights = HoursWeights.Parse("""
            {"model":"grok-4.7","effort":"low","mcpsOn":["hours-mcp"],"mcpUrls":{"hours-mcp":"https://hours-mcp.ntsa.uk/mcp"}}
            """);
        weights.MergeCatalog(models);
        Assert.Equal("https://hours-mcp.ntsa.uk/mcp", weights.McpUrls["hours-mcp"]);
        Assert.False(weights.McpUrls.ContainsKey("ask-mcp"));
        Assert.False(weights.McpUrls.ContainsKey("plan-mcp"));
        Assert.Single(weights.McpUrls);
    }

    [Fact]
    public void Prompt_passes_hours_url_user_and_odata_company()
    {
        var weights = new HoursWeights("grok-4.7", "low", new Dictionary<string, string>
        {
            ["hours-mcp"] = "https://hours-mcp.ntsa.uk/mcp",
            ["workiq"] = "https://workiq.svc.cloud.microsoft/mcp",
        });
        string url = HoursListClient.BuildListUrl("SimonB");
        var start = weights.GrokStart("SimonB", url, true);
        string prompt = start.ArgumentList[start.ArgumentList.Count - 1];
        Assert.Contains("Medatech user SimonB", prompt);
        Assert.Contains(PriorityAgentCredMan.DefaultTarget, prompt);
        Assert.Contains("Read hours only from that webhook", prompt);
        Assert.DoesNotContain(".json", prompt);
        Assert.Equal(PriorityAgentCredMan.DefaultTarget, start.Environment["PRIORITY_AGENT_MEDATECH_CREDMAN_TARGET"]);
        Assert.Contains(url, prompt);
        Assert.Contains("company " + ODataLogin.Company, prompt);
        Assert.Contains("unreported hours for SimonB", prompt);
        Assert.Contains("weekday under 8.0", prompt);
        Assert.Contains("repo_url is blank", prompt);
        Assert.False(HoursClose.BillableCloseAllowed(0, "https://github.com/SimonBarnett/hours-mcp"));
        Assert.False(HoursClose.BillableCloseAllowed(2, "  "));
        Assert.True(HoursClose.BillableCloseAllowed(1, "https://github.com/SimonBarnett/hours-mcp"));
        Assert.False(HoursClose.KeepWithdrawnProbe("", "", ""));
        Assert.Contains("calendar, Outlook, Teams", prompt);
        Assert.Equal("SimonB", start.Environment["HOURS_AGENT_USER"]);
        Assert.Equal(url, start.Environment["HOURS_AGENT_HOURS_URL"]);
        string config = start.Environment["GROK_CONFIG"] ?? "";
        Assert.Contains("https://hours-mcp.ntsa.uk/mcp", config);
        Assert.Contains("https://workiq.svc.cloud.microsoft/mcp", config);
        Assert.DoesNotContain("ask-mcp", config);
        Assert.DoesNotContain("secret-not-for-stdout", prompt, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Attempt_line_keeps_the_timeout_and_raises_the_attempt()
    {
        string first = Program.AttemptLine(1, 5, "https://priority.medatecherp.co.uk/odata/Priority/tabula.ini/live/", '|');
        string next = Program.AttemptLine(2, 4, "https://priority.medatecherp.co.uk/odata/Priority/tabula.ini/live/", '/');
        Assert.StartsWith("OData check attempt 1 timeout_s 5", first);
        Assert.StartsWith("OData check attempt 2 timeout_s 4", next);
        Assert.DoesNotContain("\n", first);
    }

    [Fact]
    public void OData_check_rejects_a_base_that_is_not_allowlisted()
    {
        string? prev = Environment.GetEnvironmentVariable("PRIORITY_AGENT_ODATA_BASE");
        try
        {
            Environment.SetEnvironmentVariable("PRIORITY_AGENT_ODATA_BASE", "https://example.invalid/odata/Priority");
            var result = ODataLogin.Check("SimonB", "secret-not-for-stdout");
            Assert.False(result.Ok);
            Assert.Contains("not allowlisted", result.Detail);
            Assert.DoesNotContain("secret-not-for-stdout", result.Detail);
        }
        finally
        {
            Environment.SetEnvironmentVariable("PRIORITY_AGENT_ODATA_BASE", prev);
        }
    }

    const string FixtureUsername = "SimonB.fixture";

    [Fact]
    public void Hours_query_user_equals_credman_fixture_username()
    {
        string? prevUser = Environment.GetEnvironmentVariable(PriorityAgentCredMan.TestUsernameEnv);
        try
        {
            Environment.SetEnvironmentVariable(PriorityAgentCredMan.TestUsernameEnv, FixtureUsername);
            var signIn = MedatechSignIn.Resolve();
            Assert.True(signIn.Ok, signIn.Detail);
            Assert.Equal(FixtureUsername, signIn.Username);

            string? capturedUrl = null;
            HoursListClient.TestFetchOverride = url =>
            {
                capturedUrl = url;
                return new HoursListClient.HoursFetchOutcome(true, "[]", "");
            };
            var fetch = HoursListClient.Fetch(signIn.Username!);
            Assert.True(fetch.Ok, fetch.Detail);
            Assert.NotNull(capturedUrl);
            Assert.Equal(
                HoursListClient.HoursBaseUrl + "?user=" + Uri.EscapeDataString(FixtureUsername),
                capturedUrl);
        }
        finally
        {
            HoursListClient.TestFetchOverride = null;
            Environment.SetEnvironmentVariable(PriorityAgentCredMan.TestUsernameEnv, prevUser);
        }
    }

    [Fact]
    public void Password_leak_fail_when_secret_appears_in_stdout()
    {
        const string secret = "fixture-test-password-do-not-print";
        string fixturePath = Path.Combine(Path.GetTempPath(), "hours-agent-login-test-" + Guid.NewGuid().ToString("N") + ".json");
        const string hoursBody = "HOURS-BODY-NOT-FOR-STDOUT";
        File.WriteAllText(fixturePath, hoursBody);
        string? prevUser = Environment.GetEnvironmentVariable(PriorityAgentCredMan.TestUsernameEnv);
        string? prevPass = Environment.GetEnvironmentVariable(PriorityAgentCredMan.TestPasswordEnv);
        string? prevFixture = Environment.GetEnvironmentVariable("HOURS_AGENT_HOURS_JSON");
        try
        {
            Environment.SetEnvironmentVariable(PriorityAgentCredMan.TestUsernameEnv, FixtureUsername);
            Environment.SetEnvironmentVariable(PriorityAgentCredMan.TestPasswordEnv, secret);
            Environment.SetEnvironmentVariable("HOURS_AGENT_HOURS_JSON", fixturePath);

            string stdout = RunHoursAgentCaptureStdout();
            Assert.DoesNotContain(secret, stdout, StringComparison.Ordinal);
            Assert.DoesNotContain(hoursBody, stdout, StringComparison.Ordinal);
            Assert.Contains("user=" + FixtureUsername, stdout, StringComparison.Ordinal);
        }
        finally
        {
            Environment.SetEnvironmentVariable(PriorityAgentCredMan.TestUsernameEnv, prevUser);
            Environment.SetEnvironmentVariable(PriorityAgentCredMan.TestPasswordEnv, prevPass);
            Environment.SetEnvironmentVariable("HOURS_AGENT_HOURS_JSON", prevFixture);
            try { File.Delete(fixturePath); } catch { /* ignore */ }
        }
    }

    [Fact]
    public void Enter_keeps_saved_username_without_a_password()
    {
        var decision = HoursLogin.Resolve("SimonB", "", enteredEmpty: true, hasStoredPassword: true);
        Assert.True(decision.Ok);
        Assert.Equal("SimonB", decision.Username);
        Assert.False(decision.ShouldPromptPassword);
    }

    [Fact]
    public void Changing_the_username_requires_a_password()
    {
        var decision = HoursLogin.Resolve("SimonB", "Other", enteredEmpty: false, hasStoredPassword: true);
        Assert.True(decision.Ok);
        Assert.Equal("Other", decision.Username);
        Assert.True(decision.ShouldPromptPassword);
    }

    [Fact]
    public void Source_must_not_log_or_print_password()
    {
        string srcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "HoursAgent"));
        if (!Directory.Exists(srcRoot))
            srcRoot = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "src", "HoursAgent"));
        foreach (string name in new[] { "Program.cs", "PriorityAgentCredMan.cs", "MedatechSignIn.cs", "HoursListClient.cs" })
        {
            string path = Path.Combine(srcRoot, name);
            Assert.True(File.Exists(path), "missing " + name);
            string text = File.ReadAllText(path);
            Assert.False(Regex.IsMatch(text, @"Console\.WriteLine\([^)]*password", RegexOptions.IgnoreCase),
                name + " must not WriteLine password");
            Assert.False(Regex.IsMatch(text, @"Info\s*\([^)]*password", RegexOptions.IgnoreCase),
                name + " must not log password");
        }
    }

    static string RunHoursAgentCaptureStdout()
    {
        string dll = Path.Combine(AppContext.BaseDirectory, "HoursAgent.dll");
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = "exec \"" + dll + "\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (string name in new[]
                 {
                     PriorityAgentCredMan.TestUsernameEnv,
                     PriorityAgentCredMan.TestPasswordEnv,
                     "HOURS_AGENT_HOURS_JSON",
                 })
        {
            string? value = Environment.GetEnvironmentVariable(name);
            if (value is not null)
                psi.Environment[name] = value;
        }

        using var proc = Process.Start(psi);
        Assert.NotNull(proc);
        string stdout = proc.StandardOutput.ReadToEnd();
        proc.WaitForExit(10_000);
        return stdout;
    }
}