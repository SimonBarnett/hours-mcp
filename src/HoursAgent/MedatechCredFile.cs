using System.Text.Json;

namespace HoursAgent;

/// <summary>
/// The grok session runs with a redirected profile, so it cannot assume the
/// interactive CredMan store. Copy the login just stored in CredMan into the
/// grok home. The password is never written to the console.
/// </summary>
public static class MedatechCredFile
{
    public static string Write(string username)
    {
        string? password = PriorityAgentCredMan.ReadPassword();
        string home = HoursWeights.GrokHomePath();
        Directory.CreateDirectory(home);
        string path = Path.Combine(home, "medatech-login.json");
        var doc = new Dictionary<string, string>
        {
            ["target"] = PriorityAgentCredMan.ResolveTarget(),
            ["username"] = username ?? "",
            ["password"] = password ?? "",
        };
        File.WriteAllText(path, JsonSerializer.Serialize(doc));
        return path;
    }
}
