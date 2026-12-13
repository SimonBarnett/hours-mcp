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
        return Parse(json);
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
        var on = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (root.TryGetProperty("mcpsOn", out var flags) && flags.ValueKind == JsonValueKind.Object)
        {
            foreach (var pair in flags.EnumerateObject())
            {
                if (pair.Value.ValueKind == JsonValueKind.True)
                    on.Add(pair.Name);
            }
        }
        var urls = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (root.TryGetProperty("mcpUrls", out var map) && map.ValueKind == JsonValueKind.Object)
        {
            foreach (var pair in map.EnumerateObject())
            {
                if (!on.Contains(pair.Name))
                    continue;
                string url = pair.Value.GetString() ?? "";
                if (url.Length > 0)
                    urls[pair.Name] = url;
            }
        }
        return new HoursWeights(model, effort, urls);
    }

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
            Process.Start(start)?.WaitForExit(20000);
        }
    }

    /// <summary>
    /// The tray starts this exe as LocalSystem. Grok then unpacks into
    /// systemprofile\.grok\runtime, which it cannot write or execute.
    /// </summary>
    public static void UseGrokHome(ProcessStartInfo start)
    {
        string home = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Bobiverse", "hours-agent");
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

    public ProcessStartInfo GrokStart(string hoursPath, bool hoursLoaded = true)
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
            ? "The hours for this session are in " + hoursPath + ". Read that file when you need them. Do not print the file contents unless asked. "
            : "The hours webhook did not answer, so there is no hours file for this session. Continue without it. ";
        args.Add(hoursLine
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
        start.Environment["HOURS_AGENT_HOURS_JSON"] = hoursPath;
        UseGrokHome(start);
        return start;
    }

    static string Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? ""
            : "";
}
