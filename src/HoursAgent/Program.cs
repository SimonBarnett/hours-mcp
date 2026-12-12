namespace HoursAgent;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length > 0 && string.Equals(args[0], "--help", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("hours-mcp — Medatech UK hours (CredMan username on webhook when not using list --user).");
            Console.WriteLine("  hours-mcp list --user <login> --date <yyyy-mm-dd>");
            return 0;
        }

        if (args.Length > 0 && string.Equals(args[0], "list", StringComparison.OrdinalIgnoreCase))
            return ListCommand.Run(args.Skip(1).ToArray());

        if (args.Length > 0 && string.Equals(args[0], "--approve", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("--approve is not available in Phase 0.");
            return 2;
        }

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