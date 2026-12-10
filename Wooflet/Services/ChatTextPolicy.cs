using System.Text.RegularExpressions;

namespace Wooflet.Services;

internal static partial class ChatTextPolicy
{
    public static bool ContainsContactInformation(string? value) =>
        !string.IsNullOrEmpty(value) && ContactInformationPattern().IsMatch(value);

    public static string SafeDisplayName(string? fullName, string fallback) =>
        string.IsNullOrWhiteSpace(fullName) || ContainsContactInformation(fullName)
            ? fallback
            : fullName.Trim();

    [GeneratedRegex(@"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}|(?<!\w)\+?\d[\d\s().-]{5,}\d(?!\w)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ContactInformationPattern();
}
