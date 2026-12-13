using System.Text.Json;
using System.Text.Json.Serialization;

namespace HoursMcp;

public sealed class BobHoursEntry
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("start")]
    public string Start { get; set; } = "";

    [JsonPropertyName("end")]
    public string End { get; set; } = "";

    [JsonPropertyName("customer")]
    public string Customer { get; set; } = "";

    [JsonPropertyName("project")]
    public string Project { get; set; } = "";
}

public static class BobHours
{
    static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = false,
    };

    public static IReadOnlyList<BobHoursEntry> ParseEntries(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("entries", out var entriesEl) || entriesEl.ValueKind != JsonValueKind.Array)
            return Array.Empty<BobHoursEntry>();

        var list = new List<BobHoursEntry>();
        foreach (var el in entriesEl.EnumerateArray())
        {
            var entry = el.Deserialize<BobHoursEntry>(JsonOptions);
            if (entry is null || string.IsNullOrWhiteSpace(entry.Id))
                continue;
            if (string.IsNullOrWhiteSpace(entry.Start))
                continue;
            list.Add(entry);
        }

        return list;
    }

    public static TimeZoneInfo LondonTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time");
        }
    }

    public static bool EntryOnLondonDate(BobHoursEntry entry, DateOnly londonDate)
    {
        if (!DateTimeOffset.TryParse(entry.Start, out var start))
            return false;
        var inLondon = TimeZoneInfo.ConvertTime(start, LondonTimeZone());
        var onDay = DateOnly.FromDateTime(inLondon.DateTime);
        return onDay == londonDate;
    }

    public static IReadOnlyList<string> EntryIdsForLondonDate(string json, DateOnly londonDate)
    {
        var ids = new List<string>();
        foreach (var entry in ParseEntries(json))
        {
            if (EntryOnLondonDate(entry, londonDate))
                ids.Add(entry.Id);
        }

        ids.Sort(StringComparer.Ordinal);
        return ids;
    }
}