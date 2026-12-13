using System.Diagnostics;
using System.Text.Json;

namespace HoursAgent;

public sealed class HoursWeights
{
    public string Model { get; }
    public string Effort { get; }
    public Dictionary<string, string> McpUrls { get; }

    public HoursWeights(string model, string effort, Dictionary<string, string> mcpUrls)
    {
        Model = model;
        Effort = effort;
        McpUrls = mcpUrls;
    }

    public static HoursWeights Load()
    {
        var cli = Path.Combine(AppContext.BaseDirectory, "agentbase-cli.exe");
        if (!File.Exists(cli))
            cli = "agentbase-cli";
        var start = new ProcessStartInfo(cli, "Hours")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        UseDotNet8(start);
        using var proc = Process.Start(start) ?? throw new InvalidOperationException("agentbase-cli did not start");
        string json = proc.StandardOutput.ReadToEnd();
        string err = proc.StandardError.ReadToEnd();
        proc.WaitForExit(15000);
        if (proc.ExitCode != 0)
            throw new InvalidOperationException(ExplainFailure(proc.ExitCode, err));
        var weights = Parse(json);
        weights.LoadWeightsCatalog();
        return weights;
    }

    public static void UseDotNet8(ProcessStartInfo start)
    {
        string root = FindDotNet8Root();
        if (root.Length == 0)
            return;
        start.Environment["DOTNET_ROOT"] = root;
        start.Environment["DOTNET_ROOT(x64)"] = root;
        string path = Environment.GetEnvironmentVariable("PATH") ?? "";
        start.Environment["PATH"] = root + Path.PathSeparator + path;
    }

    public static string FindDotNet8Root()
    {
        string[] candidates =
        {
            Path.Combine(AppContext.BaseDirectory, "dotnet"),
            Environment.GetEnvironmentVariable("DOTNET_ROOT") ?? "",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "dotnet"),
        };
        foreach (string candidate in candidates)
        {
            if (candidate.Length == 0)
                continue;
            string shared = Path.Combine(candidate, "shared", "Microsoft.NETCore.App");
            if (!Directory.Exists(shared))
                continue;
            if (Directory.GetDirectories(shared).Any(dir => Path.GetFileName(dir).StartsWith("8.", StringComparison.Ordinal)))
                return candidate;
        }
        return "";
    }

    public static string ExplainFailure(int exitCode, string stderr)
    {
        var lines = (stderr ?? "")
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Take(2)
            .ToArray();
        if (lines.Length > 0)
            return string.Join(" ", lines);
        if (exitCode == unchecked((int)0x80008096))
            return "The .NET 8 runtime is not installed, so agentbase-cli cannot load the Hours model.";
        return "agentbase-cli Hours failed (exit " + exitCode + ").";
    }

    public static HoursWeights Parse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        string model = Text(root, "model");
        string effort = Text(root, "effort");
        var urls = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (root.TryGetProperty("mcpUrls", out var map) && map.ValueKind == JsonValueKind.Object)
        {
            foreach (var pair in map.EnumerateObject())
            {
                string url = pair.Value.GetString() ?? "";
                if (IsHttpUrl(url))
                    urls[pair.Name] = url;
            }
        }
        var weights = new HoursWeights(model, effort, urls);
        weights.MergeCatalog(json);
        return weights;
    }

    /// <summary>
    /// Keep only Hours-row MCPs whose weights flag is on. The catalog lists every
    /// server; unchecked ones are not registered.
    /// </summary>
    public void MergeCatalog(string modelsJson)
    {
        using var doc = JsonDocument.Parse(modelsJson);
        JsonElement root = doc.RootElement;
        if (root.TryGetProperty("agents", out var agents) && agents.ValueKind == JsonValueKind.Array)
        {
            foreach (var row in agents.EnumerateArray())
            {
                if (!string.Equals(Text(row, "agent"), "Hours", StringComparison.OrdinalIgnoreCase))
                    continue;
                TakeInfo(row);
            }
            return;
        }
        TakeInfo(root);
    }

    void TakeInfo(JsonElement row)
    {
        if (!row.TryGetProperty("mcps", out var flags) || flags.ValueKind != JsonValueKind.Object)
            return;
        if (!row.TryGetProperty("mcpInfo", out var info) || info.ValueKind != JsonValueKind.Object)
            return;
        var selected = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in flags.EnumerateObject())
        {
            if (!IsOn(pair.Value))
                continue;
            if (!info.TryGetProperty(pair.Name, out var meta) || meta.ValueKind != JsonValueKind.Object)
                continue;
            if (!meta.TryGetProperty("url", out var urlEl) || urlEl.ValueKind != JsonValueKind.String)
                continue;
            string url = urlEl.GetString() ?? "";
            if (IsHttpUrl(url))
                selected[pair.Name] = url;
        }
        McpUrls.Clear();
        foreach (var pair in selected)
            McpUrls[pair.Key] = pair.Value;
    }

    static bool IsOn(JsonElement flag)
    {
        if (flag.ValueKind == JsonValueKind.True)
            return true;
        if (flag.ValueKind == JsonValueKind.String)
        {
            string text = flag.GetString() ?? "";
            return text.Equals("on", StringComparison.OrdinalIgnoreCase)
                || text.Equals("true", StringComparison.OrdinalIgnoreCase)
                || text == "1";
        }
        return false;
    }

    public void LoadWeightsCatalog()
    {
        string url = Environment.GetEnvironmentVariable("BOB_MODELS_WEBHOOK_URL") ?? "";
        if (url.Length == 0)
            url = "https://bob.ntsa.uk/bob/v1/models";
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            MergeCatalog(client.GetStringAsync(url).GetAwaiter().GetResult());
        }
        catch (Exception)
        {
        }
    }

    static bool IsHttpUrl(string url) =>
        url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
        || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase);

    public const string HoursMcpUrl = "https://hours-mcp.ntsa.uk/mcp";

    public const string HarvestHome = "SimonBarnett/hours-mcp";

    public void EnsureHoursCatalog()
    {
        if (!McpUrls.ContainsKey("hours-mcp"))
            McpUrls["hours-mcp"] = HoursMcpUrl;
    }

    public static void RegisterMcps(IReadOnlyDictionary<string, string> urls)
    {
        foreach (var pair in urls)
        {
            var start = new ProcessStartInfo("grok", "mcp add --transport http " + pair.Key + " " + pair.Value)
            {
                UseShellExecute = false,
            };
            UseGrokHome(start);
            ConsoleWait.WithWait("mcp " + pair.Key, () => Process.Start(start)?.WaitForExit(20000));
        }
    }

    /// <summary>
    /// The tray starts this exe as LocalSystem. Grok then unpacks into
    /// systemprofile\.grok\runtime, which it cannot write or execute.
    /// </summary>
    public static string GrokHomePath() => Path.Combine(Path.GetTempPath(), "hours-agent");

    public static void UseGrokHome(ProcessStartInfo start)
    {
        string home = GrokHomePath();
        Directory.CreateDirectory(home);
        string runtime = Path.Combine(home, "runtime");
        try
        {
            if (Directory.Exists(runtime))
                Directory.Delete(runtime, recursive: true);
        }
        catch (IOException)
        {
            runtime = Path.Combine(home, "runtime-" + Guid.NewGuid().ToString("N"));
        }
        start.Environment["USERPROFILE"] = home;
        start.Environment["HOME"] = home;
        start.Environment["GROK_AGENT_HOST_RUNTIME_DIR"] = runtime;
    }

    public ProcessStartInfo GrokStart(string user, string hoursUrl, string hoursPath, string credFile, bool hoursLoaded = true)
    {
        var args = new List<string>();
        if (Model.Length > 0)
        {
            args.Add("--model");
            args.Add(Model);
        }
        if (Effort.Length > 0)
        {
            args.Add("--reasoning-effort");
            args.Add(Effort);
        }
        string hoursLine = hoursLoaded
            ? "A copy of the webhook body is in " + hoursPath + ". Read that file when you need it. Do not print the file contents unless asked. "
            : "The hours webhook did not answer, so there is no local hours file. Use the webhook URL. ";
        args.Add("Medatech user " + user + ". "
            + "The username and password from this login are in Windows Credential Manager target "
            + PriorityAgentCredMan.DefaultTarget
            + " and in " + credFile
            + ". Read that file when you need them. Do not print the password. "
            + "Hours webhook URL " + hoursUrl + ". "
            + "You are logged into Priority OData company " + ODataLogin.Company
            + " at " + ODataLogin.WebUrl + ". "
            + "Find unreported hours for " + user + " in that Priority company. "
            + "Sum TRANSORDER_q TQUANT by CURDATE. A weekday under 8.0 hours is unreported. "
            + "Do not close a billable hours row when its evidence list is empty or repo_url is blank. "
            + "Do not leave an empty withdrawn probe in the session file. "
            + "Then look at calendar, Outlook, Teams, and the hours webhook for that user's activity. "
            + hoursLine
            + "Harvest every lesson and gap to " + HarvestHome
            + " only. Use Invoke-BobiverseHarvest.ps1 -Repo " + HarvestHome
            + " and intake -Repo " + HarvestHome
            + ". The harvest-agent-skills home is https://github.com/" + HarvestHome
            + ". Do not file Hours lessons on any other repo.");
        var start = new ProcessStartInfo("grok")
        {
            UseShellExecute = false,
        };
        foreach (string arg in args)
            start.ArgumentList.Add(arg);
        start.Environment["HOURS_AGENT_USER"] = user;
        start.Environment["HOURS_AGENT_CREDMAN_FILE"] = credFile;
        start.Environment["PRIORITY_AGENT_MEDATECH_CREDMAN_TARGET"] = PriorityAgentCredMan.ResolveTarget();
        start.Environment["HOURS_AGENT_HOURS_URL"] = hoursUrl;
        start.Environment["HOURS_AGENT_HOURS_JSON"] = hoursPath;
        start.Environment["GROK_CONFIG"] = GrokConfigJson();
        UseGrokHome(start);
        return start;
    }

    /// <summary>Selected MCP URLs for this grok process. grok reads mcp_servers from GROK_CONFIG.</summary>
    public string GrokConfigJson()
    {
        var servers = new Dictionary<string, Dictionary<string, string>>();
        foreach (var pair in McpUrls)
            servers[pair.Key] = new Dictionary<string, string> { ["url"] = pair.Value };
        return JsonSerializer.Serialize(new Dictionary<string, object> { ["mcp_servers"] = servers });
    }

    static string Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? ""
            : "";
}
