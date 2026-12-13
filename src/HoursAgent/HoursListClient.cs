namespace HoursAgent;

public static class HoursListClient
{
    public const string HoursBaseUrl = "https://bob.ntsa.uk/bob/v1/hours";

    public static string BuildListUrl(string username)
    {
        string user = (username ?? "").Trim();
        if (user.Length == 0)
            throw new ArgumentException("username required", nameof(username));
        return HoursBaseUrl + "?user=" + Uri.EscapeDataString(user);
    }

    public delegate HoursFetchOutcome FetchDelegate(string url);

    public sealed record HoursFetchOutcome(bool Ok, string Body, string Detail);

    public static FetchDelegate? TestFetchOverride { get; set; }

    public static HoursFetchOutcome Fetch(string username)
    {
        string url = BuildListUrl(username);
        if (TestFetchOverride is not null)
            return TestFetchOverride(url);

        string? fixture = Environment.GetEnvironmentVariable("HOURS_AGENT_HOURS_JSON");
        if (!string.IsNullOrWhiteSpace(fixture))
        {
            if (!File.Exists(fixture))
                return new HoursFetchOutcome(false, "", "hours fixture missing");
            return new HoursFetchOutcome(true, File.ReadAllText(fixture), "");
        }

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            using var resp = http.GetAsync(url).GetAwaiter().GetResult();
            if (!resp.IsSuccessStatusCode)
                return new HoursFetchOutcome(false, "", "hours GET HTTP " + (int)resp.StatusCode);
            string body = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            return new HoursFetchOutcome(true, body, "");
        }
        catch (TaskCanceledException)
        {
            return new HoursFetchOutcome(false, "", "The hours webhook did not answer in time (" + url + ").");
        }
        catch (Exception ex)
        {
            return new HoursFetchOutcome(false, "", "The hours webhook failed (" + ex.Message + ").");
        }
    }
}