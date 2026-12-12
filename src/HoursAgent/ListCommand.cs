namespace HoursAgent;

public static class ListCommand
{
    public static int Run(IReadOnlyList<string> args)
    {
        PriorityOData.ResetPostCountForTests();

        string? user = null;
        string? dateRaw = null;
        for (int i = 0; i < args.Count; i++)
        {
            string a = args[i];
            if (string.Equals(a, "--user", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Count)
            {
                user = args[++i];
                continue;
            }

            if (string.Equals(a, "--date", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Count)
            {
                dateRaw = args[++i];
                continue;
            }

            Console.Error.WriteLine("unknown argument: " + a);
            return 2;
        }

        if (string.IsNullOrWhiteSpace(user))
        {
            Console.Error.WriteLine("list requires --user <login>");
            return 2;
        }

        if (string.IsNullOrWhiteSpace(dateRaw) || !DateOnly.TryParse(dateRaw, out var date))
        {
            Console.Error.WriteLine("list requires --date <yyyy-mm-dd>");
            return 2;
        }

        user = user.Trim();
        var fetch = HoursListClient.Fetch(user);
        if (!fetch.Ok)
        {
            Console.Error.WriteLine(fetch.Detail);
            return 3;
        }

        var entries = HoursEntryList.ParseJson(fetch.Body, out string? parseError);
        if (parseError is not null)
        {
            Console.Error.WriteLine(parseError);
            return 4;
        }

        var forDay = new List<HoursEntry>();
        foreach (var entry in entries)
        {
            if (!HoursEntryList.TryGetLondonDate(entry.Start, out var londonDate, out string? dateError))
            {
                Console.Error.WriteLine(dateError);
                return 5;
            }

            if (londonDate == date)
                forDay.Add(entry);
        }

        forDay.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

        Console.WriteLine("hours-mcp list " + date.ToString("yyyy-MM-dd") + " user=" + user);
        foreach (var entry in forDay)
        {
            Console.WriteLine(
                "id=" + entry.Id +
                " start=" + entry.Start +
                " end=" + entry.End +
                " customer=" + entry.Customer +
                " project=" + entry.Project);
        }

        Console.WriteLine("odata_post_count=" + PriorityOData.PostCount);
        return 0;
    }
}