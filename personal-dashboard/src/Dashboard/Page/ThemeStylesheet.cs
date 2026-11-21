using System.Text.RegularExpressions;

namespace PersonalDashboard.Page;

public static partial class ThemeStylesheet
{
    public static string For(string name, string? workspaceTheme)
    {
        if (workspaceTheme is null)
        {
            return PageAssets.Theme(name);
        }
        EnsureNoFileIsLoaded(name, workspaceTheme);
        EnsureEveryToken(name, workspaceTheme);
        return workspaceTheme;
    }

    private static void EnsureNoFileIsLoaded(string name, string workspaceTheme)
    {
        if (FileReference().IsMatch(workspaceTheme))
        {
            throw new InvalidOperationException($"Workspace theme themes/{name}.css loads a file. The page must stay static, so use no @import and inline every image or font as a data: URL.");
        }
    }

    private static void EnsureEveryToken(string name, string workspaceTheme)
    {
        var defined = Tokens(workspaceTheme);
        var missing = Tokens(PageAssets.Theme("default")).Where(token => !defined.Contains(token)).Order(StringComparer.Ordinal).ToList();
        if (missing.Count > 0)
        {
            throw new InvalidOperationException($"Workspace theme themes/{name}.css does not define {string.Join(", ", missing)}. Copy a built-in theme to start one.");
        }
    }

    private static HashSet<string> Tokens(string css) =>
        TokenDefinition().Matches(css).Select(match => match.Groups["token"].Value).ToHashSet();

    [GeneratedRegex("""@import|(?:url|image-set)\((?>\s*['"]?)(?!data:)""", RegexOptions.IgnoreCase)]
    private static partial Regex FileReference();

    [GeneratedRegex(@"(?<token>--[a-z0-9-]+)\s*:")]
    private static partial Regex TokenDefinition();
}
