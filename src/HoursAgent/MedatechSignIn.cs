namespace HoursAgent;

/// <summary>Medatech UK sign-in: CredMan username only is used for the hours webhook.</summary>
public static class MedatechSignIn
{
    public sealed record Result(bool Ok, string? Username, string Detail);

    public static Result Resolve()
    {
        string target = PriorityAgentCredMan.ResolveTarget();
        string? user = PriorityAgentCredMan.ReadUsername(target);
        if (string.IsNullOrWhiteSpace(user))
            return new Result(false, null, "Medatech UK account not found in CredMan (" + target + ").");
        return new Result(true, user.Trim(), "signed in");
    }
}