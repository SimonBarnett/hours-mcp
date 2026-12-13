namespace HoursAgent;

/// <summary>
/// Enter on the shown username reuses it and does not ask for a password.
/// A typed username, or no stored password, asks for one.
/// </summary>
public static class HoursLogin
{
    public static string FormatUsernamePrompt(string? saved) =>
        string.IsNullOrWhiteSpace(saved) ? "Medatech username: " : "Medatech username [" + saved.Trim() + "]: ";

    public const string PasswordPrompt = "Medatech password (* hidden): ";

    public static Decision Resolve(string? savedUsername, string? typed, bool enteredEmpty, bool hasStoredPassword)
    {
        string? bound = string.IsNullOrWhiteSpace(typed) ? savedUsername : typed.Trim();
        if (string.IsNullOrWhiteSpace(bound))
            return new Decision(false, null, true, "Medatech username required.");
        bool typedName = !string.IsNullOrWhiteSpace(typed);
        bool skipPassword = enteredEmpty && !typedName && hasStoredPassword;
        bool askPassword = !skipPassword && (!hasStoredPassword || typedName);
        return new Decision(true, bound.Trim(), askPassword, askPassword ? null : "reuse stored password");
    }

    public sealed record Decision(bool Ok, string? Username, bool ShouldPromptPassword, string? Detail);
}
