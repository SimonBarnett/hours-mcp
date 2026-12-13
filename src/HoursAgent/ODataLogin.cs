using System.Net.Http.Headers;
using System.Text;

namespace HoursAgent;

/// <summary>
/// Same Medatech UK OData check as Priority Agent: allowlisted base, company live, basic auth.
/// The password is never written to the console.
/// </summary>
public static class ODataLogin
{
    public const string WebUrl = "https://priority.medatecherp.co.uk";
    public const string Company = "live";
    public const string DefaultBase = "https://priority.medatecherp.co.uk/odata/Priority";

    public static readonly string[] DefaultBases =
    {
        DefaultBase,
        "https://p.priority-connect.online/odata/Priority",
    };

    public static Func<string, string, string, string, (bool Ok, string Detail)>? TestCheck { get; set; }

    public static string? ResolveBase()
    {
        string? env = Environment.GetEnvironmentVariable("PRIORITY_AGENT_ODATA_BASE");
        string pick = string.IsNullOrWhiteSpace(env) ? DefaultBase : env.Trim().TrimEnd('/');
        return IsAllowed(pick) ? pick : null;
    }

    public static bool IsAllowed(string? baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            return false;
        string norm = baseUrl.Trim().TrimEnd('/');
        foreach (string allowed in DefaultBases)
        {
            if (string.Equals(norm, allowed.TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public static string CompanyServiceUrl(string odataBase) =>
        odataBase.TrimEnd('/') + "/tabula.ini/" + Company + "/";

    public const int AttemptTimeoutSeconds = 5;
    public const int WindowSeconds = 60;

    public static (bool Ok, bool TimedOut, string Detail) Check(string user, string password, int timeoutSeconds = AttemptTimeoutSeconds)
    {
        if (TestCheck is not null)
        {
            var probed = TestCheck(user, password, ResolveBase() ?? "", Company);
            bool timedOut = !probed.Ok && probed.Detail.Contains("did not answer", StringComparison.OrdinalIgnoreCase);
            return (probed.Ok, timedOut, probed.Detail);
        }
        string? odataBase = ResolveBase();
        if (odataBase is null)
            return (false, false, "OData base is missing or not allowlisted.");
        if (string.IsNullOrEmpty(password))
            return (false, false, "Medatech password is required for the OData check.");
        string url = CompanyServiceUrl(odataBase);
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(Math.Max(1, timeoutSeconds)) };
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            string cred = Convert.ToBase64String(Encoding.UTF8.GetBytes(user + ":" + password));
            req.Headers.Authorization = new AuthenticationHeaderValue("Basic", cred);
            using var resp = http.Send(req);
            if (!resp.IsSuccessStatusCode)
                return (false, false, "OData login failed HTTP " + (int)resp.StatusCode + " company " + Company + " url " + url);
            return (true, false, "OData check ok company " + Company + " url " + url);
        }
        catch (TaskCanceledException)
        {
            return (false, true, "OData login did not answer in time (" + url + ").");
        }
        catch (Exception ex)
        {
            bool timedOut = ex.Message.Contains("timed out", StringComparison.OrdinalIgnoreCase);
            return (false, timedOut, "OData login failed (" + ex.Message + ").");
        }
    }
}
