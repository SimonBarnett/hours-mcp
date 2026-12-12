namespace HoursMcp;

/// <summary>Priority TRANSORDER_q OData writes. List and draft paths must not call Post.</summary>
public static class PriorityOData
{
    public static int PostCount { get; private set; }

    public static void ResetPostCountForTests() => PostCount = 0;

    public static void Post(string _)
    {
        PostCount++;
    }
}