namespace Wooflet.Models;

public static class UserRoles
{
    public const string Owner = "Owner";
    public const string Walker = "Walker";

    public static IReadOnlyList<string> All { get; } = Array.AsReadOnly(new[] { Owner, Walker });
}
