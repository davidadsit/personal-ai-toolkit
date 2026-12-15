using static PersonalDashboard.Page.InlineMarkdown;

namespace PersonalDashboard.Page;

public static class PanelCount
{
    public static string Render(int count) => Render(count.ToString(System.Globalization.CultureInfo.InvariantCulture));

    public static string Render(string text) => $""" <span class="panel-count">({Encode(text)})</span>""";
}
