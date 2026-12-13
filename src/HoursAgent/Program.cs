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
        var signIn = MedatechSignIn.Resolve();
        if (!signIn.Ok || string.IsNullOrEmpty(signIn.Username))
        {
            Console.Error.WriteLine(signIn.Detail);
            return 1;
        }

        string user = signIn.Username;
        Console.WriteLine("HoursAgent signed in Medatech UK user=" + user);

        var fetch = HoursListClient.Fetch(user);
        if (!fetch.Ok)
        {
            Console.Error.WriteLine(fetch.Detail);
            return 2;
        }

        if (fetch.Body.Length > 0)
            Console.WriteLine(fetch.Body);
        return 0;
    }
}
