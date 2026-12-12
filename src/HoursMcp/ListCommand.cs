namespace HoursMcp;

public static class ListCommand
{
    public static int Run(string user, string dateText)
    {
        user = (user ?? "").Trim();
        if (user.Length == 0)
        {
            Console.Error.WriteLine("list requires --user");
            return 1;
        }

        if (!DateOnly.TryParseExact(dateText, "yyyy-MM-dd", out var londonDate))
        {
            Console.Error.WriteLine("list requires --date yyyy-mm-dd");
            return 1;
        }

        var fetch = HoursListClient.Fetch(user);
        if (!fetch.Ok)
        {
            Console.Error.WriteLine(fetch.Detail);
            return 2;
        }

        var ids = BobHours.EntryIdsForLondonDate(fetch.Body, londonDate);

        Console.WriteLine("hours-mcp list " + londonDate.ToString("yyyy-MM-dd") + " user=" + user);
        Console.WriteLine("id");
        foreach (var id in ids)
            Console.WriteLine(id);
        Console.WriteLine("odata_post_count=" + PriorityOData.PostCount);
        return 0;
    }
}