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
            string? password = PriorityAgentCredMan.ReadPassword();
            var odata = ODataLogin.Check(user, password ?? "");
            if (!odata.Ok)
            {
                Console.Error.WriteLine(odata.Detail);
                return 2;
            }
            Console.WriteLine(odata.Detail + " user=" + user);
        }

        var fetch = HoursListClient.Fetch(user);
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
                weights = HoursWeights.Load();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("agentBase: " + ex.Message);
                return 3;
            }
            weights.EnsureHoursCatalog();
            HoursWeights.RegisterMcps(weights.McpUrls);
            string hoursUrl = HoursListClient.BuildListUrl(user);
            using var grok = Process.Start(weights.GrokStart(user, hoursUrl, hoursPath, fetch.Ok));
            grok?.WaitForExit();
            return grok?.ExitCode ?? 4;
        }
        finally
        {
            try { File.Delete(hoursPath); } catch { /* best effort */ }
        }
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
