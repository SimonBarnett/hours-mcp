namespace HoursMcp;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length == 0 || string.Equals(args[0], "--help", StringComparison.OrdinalIgnoreCase)
            || string.Equals(args[0], "-h", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("hours-mcp — Medatech UK hours console (Bob /hours, Priority OData after --approve).");
            Console.WriteLine("  hours-mcp list --user <login> --date <yyyy-mm-dd>");
            return 0;
        }

        if (!string.Equals(args[0], "list", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("unknown command: " + args[0]);
            return 1;
        }

        string? user = null;
        string? date = null;
        for (int i = 1; i < args.Length; i++)
        {
            if (string.Equals(args[i], "--user", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                user = args[++i];
                continue;
            }

            if (string.Equals(args[i], "--date", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                date = args[++i];
            }
        }

        if (user is null || date is null)
        {
            Console.Error.WriteLine("list requires --user and --date");
            return 1;
        }

        if (args.Any(a => string.Equals(a, "--approve", StringComparison.OrdinalIgnoreCase)))
        {
            Console.Error.WriteLine("--approve is not implemented in this phase");
            return 1;
        }

        return ListCommand.Run(user, date);
    }
}