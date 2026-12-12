namespace HoursAgent;

/// <summary>Priority OData writes (Phase 0: stub only; no live POST without --approve).</summary>
public static class PriorityOData
{
    public static int PostCount { get; private set; }

    public static void ResetPostCountForTests() => PostCount = 0;

    /// <summary>Called only from --approve path (not Phase 0 list).</summary>
    public static bool TryPost(string draftId, out string detail)
    {
        detail = "";
        PostCount++;
        return false;
    }
}