using PersonalDashboard.Page;

namespace PersonalDashboard.Tests.Page;

public class ThemeStylesheetTests
{
    private static readonly string CompleteTheme = PageAssets.Theme("default");

    [Fact]
    public void Built_in_theme_is_used_without_a_workspace_theme()
    {
        Assert.Equal(PageAssets.Theme("autumn"), ThemeStylesheet.For("autumn", workspaceTheme: null));
    }

    [Fact]
    public void Workspace_theme_is_used_when_present()
    {
        var workspaceTheme = CompleteTheme + "\n:root { --accent: #0e7bfb; }";

        Assert.Equal(workspaceTheme, ThemeStylesheet.For("company", workspaceTheme));
    }

    [Theory]
    [InlineData("@import \"brand.css\";")]
    [InlineData("@font-face { font-family: Brand; src: url(\"https://fonts.example.com/brand.woff2\"); }")]
    [InlineData("body { background: url(logo.png); }")]
    [InlineData("body { background-image: image-set(\"logo.png\" 1x); }")]
    public void Workspace_theme_that_loads_a_file_stops_generation(string rule)
    {
        var error = Assert.Throws<InvalidOperationException>(() => ThemeStylesheet.For("company", CompleteTheme + "\n" + rule));

        Assert.Contains("themes/company.css", error.Message);
        Assert.Contains("data:", error.Message);
    }

    [Fact]
    public void Workspace_theme_may_inline_images_as_data_urls()
    {
        var workspaceTheme = PageAssets.Theme("autumn");

        Assert.Equal(workspaceTheme, ThemeStylesheet.For("company", workspaceTheme));
    }

    [Fact]
    public void Workspace_theme_may_space_a_data_url_inside_its_brackets()
    {
        var workspaceTheme = CompleteTheme + "\n@font-face { font-family: Brand; src: url( \"data:font/woff2;base64,AAAA\" ); }";

        Assert.Equal(workspaceTheme, ThemeStylesheet.For("company", workspaceTheme));
    }

    [Fact]
    public void Workspace_theme_missing_a_token_names_the_missing_tokens()
    {
        var workspaceTheme = string.Join("\n", CompleteTheme.Split('\n').Where(line => !line.Contains("--pill:") && !line.Contains("--muted:")));

        var error = Assert.Throws<InvalidOperationException>(() => ThemeStylesheet.For("company", workspaceTheme));

        Assert.Contains("themes/company.css", error.Message);
        Assert.Contains("--muted, --pill", error.Message);
    }
}
