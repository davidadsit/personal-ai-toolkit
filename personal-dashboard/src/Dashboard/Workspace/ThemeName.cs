using System.Text.RegularExpressions;

namespace PersonalDashboard.Workspace;

public static partial class ThemeName
{
    public static bool IsValid(string name) => Pattern().IsMatch(name);

    [GeneratedRegex("^[a-z][a-z0-9-]*$")]
    private static partial Regex Pattern();
}
