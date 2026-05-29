namespace PromptVault.Api.Services;

public static class PasswordPolicy
{
    public static (bool ok, string? error) Validate(string password)
    {
        if (password.Length < 8)
            return (false, "Password must be at least 8 characters.");
        if (!password.Any(char.IsUpper))
            return (false, "Password must contain an uppercase letter.");
        if (!password.Any(char.IsLower))
            return (false, "Password must contain a lowercase letter.");
        if (!password.Any(char.IsDigit))
            return (false, "Password must contain a digit.");
        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            return (false, "Password must contain a symbol.");
        return (true, null);
    }
}
