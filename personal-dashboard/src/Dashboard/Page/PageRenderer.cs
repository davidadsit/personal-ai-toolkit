using System.Globalization;
using static PersonalDashboard.Page.InlineMarkdown;

namespace PersonalDashboard.Page;

public static class PageRenderer
{
    public static string Render(PageContent content)
    {
        var settings = content.Snapshot.Settings;
        var generated = content.GeneratedAt.ToString("yyyy-MM-dd h:mm tt", CultureInfo.InvariantCulture);
        return $"""
            <!doctype html>
            <html lang="en">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>Dashboard</title>
            <link rel="icon" type="image/svg+xml" href="{PageAssets.FaviconDataUri}">
            <style>
            {ThemeStylesheet.For(settings.Theme, content.Snapshot.WorkspaceTheme)}
            {PageAssets.Styles}
            </style>
            </head>
            <body data-reload-seconds="{settings.ReloadSeconds}" data-generated="{content.GeneratedAt.ToString("O", CultureInfo.InvariantCulture)}">
            {WeatherBanner.Render(settings.Weather, content.Snapshot.Weather)}
            <main id="work">
            <div class="title-row"><h1>Dashboard</h1>{ReportSection.Bell(content.Snapshot.Report)}</div>
            <p class="generated">Generated {generated} {Encode(settings.TimeZoneLabel)}. It checks for updates every {settings.ReloadSeconds} seconds.</p>
            {ProjectListSection.Render(content.Board)}
            {BoardSection.Render(content.Board)}
            </main>
            <aside id="panels">
            {MeetingsSection.Render(content.Snapshot.Meetings, settings, content.Today)}
            {string.Concat(content.Snapshot.ListPanels.Select(ListPanelSection.Render))}
            {EmailsSection.Render(content.Snapshot.Emails)}
            {OpenItemsSection.Render(content.Snapshot.OpenItems, content.Board.Projects)}
            </aside>
            {ReportSection.Dialog(content.Snapshot.Report)}
            <script>
            {PageAssets.Script}
            </script>
            </body>
            </html>
            """;
    }
}
