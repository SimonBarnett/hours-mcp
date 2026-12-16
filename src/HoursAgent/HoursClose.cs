namespace HoursAgent;

/// <summary>A billable close needs evidence and a repo URL. Empty withdrawn probes are not kept.</summary>
public static class HoursClose
{
    public static bool BillableCloseAllowed(int evidenceCount, string? repoUrl) =>
        evidenceCount > 0 && !string.IsNullOrWhiteSpace(repoUrl);

    public static bool WebhookAutoCloseAllowed(int evidenceCount, string? repoUrl) =>
        BillableCloseAllowed(evidenceCount, repoUrl);

    public static bool KeepWithdrawnProbe(string? description, string? customer, string? project) =>
        !string.IsNullOrWhiteSpace(description)
        || !string.IsNullOrWhiteSpace(customer)
        || !string.IsNullOrWhiteSpace(project);
}
