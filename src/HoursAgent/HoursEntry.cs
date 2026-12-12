using System.Text.Json;

namespace HoursAgent;

public sealed record HoursEntry(
    string Id,
    string Start,
    string End,
    string Customer,
    string Project)
{
    public static bool TryParseElement(JsonElement el, out HoursEntry? entry, out string? error)
    {
        entry = null;
        error = null;
        if (el.ValueKind != JsonValueKind.Object)
        {
            error = "entry is not an object";
            return false;
        }

        string? id = ReadString(el, "id");
        string? start = ReadString(el, "start");
        string? end = ReadString(el, "end");
        string? customer = ReadString(el, "customer");
        string? project = ReadString(el, "project");

        if (id is null) { error = "missing id"; return false; }
        if (start is null) { error = "missing start"; return false; }
        if (end is null) { error = "missing end"; return false; }
        if (customer is null) { error = "missing customer"; return false; }
        if (project is null) { error = "missing project"; return false; }

        entry = new HoursEntry(id, start, end, customer, project);
        return true;
    }

    static string? ReadString(JsonElement el, string name)
    {
        if (!el.TryGetProperty(name, out var prop) || prop.ValueKind != JsonValueKind.String)
            return null;
        string s = prop.GetString() ?? "";
        return s.Length > 0 ? s : null;
    }
}

public static class HoursEntryList
{
    public static IReadOnlyList<HoursEntry> ParseJson(string json, out string? error)
    {
        error = null;
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
            {
                error = "hours body is not a JSON array";
                return Array.Empty<HoursEntry>();
            }

            var list = new List<HoursEntry>();
            foreach (var el in doc.RootElement.EnumerateArray())
            {
                if (!HoursEntry.TryParseElement(el, out var entry, out var entryError) || entry is null)
                {
                    error = entryError ?? "invalid entry";
                    return Array.Empty<HoursEntry>();
                }

                list.Add(entry);
            }

            return list;
        }
        catch (JsonException ex)
        {
            error = "hours JSON invalid (" + ex.Message + ")";
            return Array.Empty<HoursEntry>();
        }
    }

    public static bool TryGetLondonDate(string startIso, out DateOnly londonDate, out string? error)
    {
        londonDate = default;
        error = null;
        if (!DateTimeOffset.TryParse(startIso, out var dto))
        {
            error = "invalid start datetime: " + startIso;
            return false;
        }

        TimeZoneInfo london;
        try
        {
            london = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows() ? "GMT Standard Time" : "Europe/London");
        }
        catch (TimeZoneNotFoundException)
        {
            error = "Europe/London timezone not found";
            return false;
        }

        var local = TimeZoneInfo.ConvertTime(dto, london);
        londonDate = DateOnly.FromDateTime(local.DateTime);
        return true;
    }
}