using System.Diagnostics;
using System.Runtime.InteropServices;

namespace HoursAgent;

public static class Program
{
    public const string ExitEnv = "HOURS_AGENT_EXIT";

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool AllocConsole();

    [DllImport("kernel32.dll")]
    static extern IntPtr GetConsoleWindow();

    public static bool IsHelp(string[] args) =>
        args.Length > 0 && string.Equals(args[0], "--help", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Tray starts this exe with no console. Stay open there so the operator can read the list.
    /// Redirected stdout (tests) and HOURS_AGENT_EXIT=1 return immediately.
    /// </summary>
    public static bool ShouldStayOpen()
    {
        if (string.Equals(Environment.GetEnvironmentVariable(ExitEnv), "1", StringComparison.Ordinal))
            return false;
        try
        {
            if (Console.IsInputRedirected || Console.IsOutputRedirected)
                return false;
        }
        catch (IOException)
        {
            return false;
        }
        return true;
    }

    static void EnsureVisibleConsole()
    {
        if (!ShouldStayOpen())
            return;
        if (GetConsoleWindow() != IntPtr.Zero)
            return;
        AllocConsole();
    }

    public static int Main(string[] args)
    {
        if (IsHelp(args))
        {
            Console.WriteLine("HoursAgent — Medatech UK hours (CredMan username only on webhook).");
            return 0;
        }

        EnsureVisibleConsole();
        int code = RunSession();
        if (ShouldStayOpen())
        {
            Console.WriteLine("HoursAgent is staying open. Press Enter to exit.");
            Console.ReadLine();
        }
        return code;
    }

    static int RunSession()
    {
        var signIn = ShouldStayOpen() ? PromptSignIn() : MedatechSignIn.Resolve();
        if (!signIn.Ok || string.IsNullOrEmpty(signIn.Username))
        {
            Console.Error.WriteLine(signIn.Detail);
            return 1;
        }

        string user = signIn.Username;
        Console.WriteLine("HoursAgent signed in Medatech UK user=" + user);

        if (ShouldStayOpen())
        {
            int odataCode = RunODataLogin(user);
            if (odataCode != 0)
                return odataCode;
        }

        var fetch = ConsoleWait.WithWait("hours " + HoursListClient.HoursBaseUrl, () => HoursListClient.Fetch(user));
        if (!fetch.Ok)
            Console.Error.WriteLine(fetch.Detail + " Starting the agent without a hours file.");

        if (!ShouldStayOpen())
            return fetch.Ok ? 0 : 2;

        string hoursPath = Path.Combine(Path.GetTempPath(), "hours-agent-" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(hoursPath, fetch.Ok ? fetch.Body : "[]");
        try
        {
            HoursWeights weights;
            try
            {
                weights = ConsoleWait.WithWait("models", HoursWeights.Load);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("agentBase: " + ex.Message);
                return 3;
            }
            HoursWeights.RegisterMcps(weights.McpUrls);
            string hoursUrl = HoursListClient.BuildListUrl(user);
            string credFile = MedatechCredFile.Write(user);
            using var grok = Process.Start(weights.GrokStart(user, hoursUrl, hoursPath, credFile, fetch.Ok));
            grok?.WaitForExit();
            return grok?.ExitCode ?? 4;
        }
        finally
        {
            try { File.Delete(hoursPath); } catch { /* best effort */ }
        }
    }

    /// <summary>
    /// Same OData login as Priority Agent: print each attempt and URL, spinner while it waits,
    /// a 5-second try every time for one minute, then Retry / Cancel on the selector.
    /// </summary>
    static int RunODataLogin(string user)
    {
        string? password = PriorityAgentCredMan.ReadPassword();
        string? odataBase = ODataLogin.ResolveBase();
        if (odataBase is null)
        {
            Console.Error.WriteLine("OData base is missing or not allowlisted.");
            return 2;
        }
        if (string.IsNullOrEmpty(password))
        {
            Console.Error.WriteLine("Medatech password is required for the OData check.");
            return 2;
        }
        Console.WriteLine("OData " + ODataLogin.WebUrl);
        Console.WriteLine("Priority company " + ODataLogin.Company);
        string url = ODataLogin.CompanyServiceUrl(odataBase);
        while (true)
        {
            var window = Stopwatch.StartNew();
            int attempt = 0;
            (bool Ok, bool TimedOut, string Detail) last = (false, true, "");
            while (window.Elapsed < TimeSpan.FromSeconds(ODataLogin.WindowSeconds))
            {
                attempt++;
                var started = Stopwatch.StartNew();
                var check = Task.Run(() => ODataLogin.Check(user, password, ODataLogin.AttemptTimeoutSeconds));
                int glyph = 0;
                while (!check.IsCompleted)
                {
                    int left = Math.Max(0, ODataLogin.AttemptTimeoutSeconds - (int)started.Elapsed.TotalSeconds);
                    WriteAttemptLine(attempt, left, url, ConsoleWait.Glyphs[glyph % ConsoleWait.Glyphs.Length]);
                    glyph++;
                    if (!check.Wait(80))
                        continue;
                    break;
                }
                last = check.Result;
                if (last.Ok)
                {
                    ClearAttemptLine();
                    Console.WriteLine("OData check ok attempt " + attempt + " elapsed_ms " + (int)started.Elapsed.TotalMilliseconds + " user=" + user);
                    return 0;
                }
                if (!last.TimedOut)
                {
                    ClearAttemptLine();
                    Console.Error.WriteLine("OData connection failed: attempt " + attempt
                        + " elapsed_ms " + (int)started.Elapsed.TotalMilliseconds
                        + " timeout_s " + ODataLogin.AttemptTimeoutSeconds
                        + " url " + url
                        + " " + last.Detail);
                    return 2;
                }
            }
            ClearAttemptLine();
            var retryPick = ConsolePick.PickListWithDismiss(new[] { "Retry", "Cancel" }, "OData timed out:");
            if (retryPick.Dismiss == PickDismiss.Back || retryPick.Index is null or 1)
                return 2;
        }
    }

    public static string AttemptLine(int attempt, int secondsLeft, string url, char glyph) =>
        "OData check attempt " + attempt + " timeout_s " + secondsLeft + " " + glyph + " " + url;

    static void WriteAttemptLine(int attempt, int secondsLeft, string url, char glyph)
    {
        string line = AttemptLine(attempt, secondsLeft, url, glyph);
        int width = 120;
        try { width = Math.Max(40, Console.WindowWidth - 1); }
        catch (IOException) { }
        if (line.Length > width)
            line = line.Substring(0, width);
        Console.Write("\r" + line.PadRight(width));
    }

    static void ClearAttemptLine()
    {
        int width = 120;
        try { width = Math.Max(40, Console.WindowWidth - 1); }
        catch (IOException) { }
        Console.Write("\r" + new string(' ', width) + "\r");
    }

    static MedatechSignIn.Result PromptSignIn()
    {
        string? saved = PriorityAgentCredMan.ReadUsername();
        bool hasPassword = PriorityAgentCredMan.HasPassword();
        Console.Write(HoursLogin.FormatUsernamePrompt(saved));
        string? typed = Console.ReadLine()?.Trim();
        bool empty = string.IsNullOrEmpty(typed);
        var decision = HoursLogin.Resolve(saved, typed, empty, hasPassword);
        if (!decision.Ok || string.IsNullOrEmpty(decision.Username))
            return new MedatechSignIn.Result(false, null, decision.Detail ?? "Medatech username required.");
        if (decision.ShouldPromptPassword)
        {
            Console.Write(HoursLogin.PasswordPrompt);
            string secret = ReadMasked();
            if (!PriorityAgentCredMan.Write(decision.Username, secret))
                return new MedatechSignIn.Result(false, null, "Medatech credentials were not saved.");
        }
        return new MedatechSignIn.Result(true, decision.Username, "signed in");
    }

    static string ReadMasked()
    {
        var chars = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return chars.ToString();
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (chars.Length > 0)
                {
                    chars.Length--;
                    Console.Write("\b \b");
                }
                continue;
            }
            if (!char.IsControl(key.KeyChar))
            {
                chars.Append(key.KeyChar);
                Console.Write('*');
            }
        }
    }
}
