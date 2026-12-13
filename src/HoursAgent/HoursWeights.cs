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
        using var proc = Process.Start(start) ?? throw new InvalidOperationException("agentbase-cli did not start");
        string json = proc.StandardOutput.ReadToEnd();
        proc.WaitForExit(15000);
        if (proc.ExitCode != 0)
            throw new InvalidOperationException("agentbase-cli Hours exited " + proc.ExitCode);
        return Parse(json);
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
            Process.Start(new ProcessStartInfo("grok", "mcp add --transport http " + pair.Key + " " + pair.Value)
            {
                UseShellExecute = false,
            })?.WaitForExit(20000);
        }
    }

    public ProcessStartInfo GrokStart(string hoursPath)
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
        args.Add("The hours for this session are in " + hoursPath
            + ". Read that file when you need them. Do not print the file contents unless asked. "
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
        return start;
    }

    static string Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? ""
            : "";
}
