using System.Globalization;
using PersonalDashboard.Feeds;
using PersonalDashboard.Workspace;
using static PersonalDashboard.Page.InlineMarkdown;

namespace PersonalDashboard.Page;

public static class ListPanelSection
{
    private const string LinkPrefix = "https://";

    public static string Render(ListPanel panel) => $"""
        <section id="panel-{Encode(panel.Settings.Feed)}" class="list-panel">
        <h2 class="label">{Encode(panel.Settings.Title ?? "")}{Count(panel)}</h2>
        {Body(panel)}
        </section>
        """;

    private const string StatusSeparator = " · ";

    private static string Count(ListPanel panel)
    {
        if (panel.Feed is null)
        {
            return "";
        }
        var rows = panel.Feed.Rows ?? [];
        var labels = panel.Settings.CountByStatus;
        if (labels is null || labels.Count == 0)
        {
            return PanelCount.Render(rows.Count);
        }
        var stages = rows.Select(row => StatusStage(row.Status)).ToList();
        var counts = labels.Select(label => $"{label} {stages.Count(stage => string.Equals(stage, label, StringComparison.OrdinalIgnoreCase))}").ToList();
        var other = stages.Count(stage => !labels.Contains(stage, StringComparer.OrdinalIgnoreCase));
        if (other > 0)
        {
            counts.Add($"Other {other}");
        }
        return PanelCount.Render(string.Join(StatusSeparator, counts));
    }

    private static string StatusStage(string? status)
    {
        var text = status ?? "";
        var at = text.LastIndexOf(StatusSeparator, StringComparison.Ordinal);
        return (at < 0 ? text : text[(at + StatusSeparator.Length)..]).Trim();
    }

    private static string Body(ListPanel panel)
    {
        var feed = panel.Feed;
        if (feed is null)
        {
            return """<p class="muted">No data yet. Run /dashboard.</p>""";
        }
        var refreshed = $"""<p class="refreshed">Refreshed {Encode(RefreshedTime.ToDisplay(feed.Refreshed ?? ""))}</p>""";
        var rows = feed.Rows ?? [];
        if (rows.Count == 0)
        {
            return $"""{refreshed}<p>Nothing to show.</p>""";
        }
        var groups = rows.OrderBy(SortKey).GroupBy(row => ParseDate(row.Date));
        return refreshed + string.Concat(groups.Select(group => RenderGroup(group, panel.Icons)));
    }

    private static string RenderGroup(IGrouping<DateOnly?, ListPanelRow> group, IReadOnlyDictionary<string, string> icons)
    {
        var heading = group.Key is { } date ? date.ToString("ddd M/d", CultureInfo.InvariantCulture) : "No date";
        return $"""<h3 class="row-date">{heading}</h3><ul>{string.Concat(group.Select(row => RenderRow(row, icons)))}</ul>""";
    }

    private static (DateOnly Date, TimeOnly Time) SortKey(ListPanelRow row) =>
        (ParseDate(row.Date) ?? DateOnly.MaxValue, ParseTime(row.Time) ?? TimeOnly.MinValue);

    private static string RenderRow(ListPanelRow row, IReadOnlyDictionary<string, string> icons)
    {
        var icon = icons.TryGetValue(row.Icon ?? "", out var dataUri) ? $"""<img class="row-icon" src="{Encode(dataUri)}" alt="">""" : "";
        var title = ToHtml(row.Title ?? "");
        var subtitle = string.IsNullOrEmpty(row.Subtitle) ? "" : $"""<div class="muted">{ToHtml(row.Subtitle)}</div>""";
        return $"""
            <li class="list-row">
            <div class="row-main"><div class="row-title">{icon}{(IsHttps(row.Link) ? Link(row.Link!, title) : title)}</div>{subtitle}</div>
            <div class="row-status">{Status(row)}</div>
            <div class="row-when">{Time(row)}</div>
            </li>
            """;
    }

    private static string Status(ListPanelRow row)
    {
        var status = ToHtml(row.Status ?? "");
        return IsHttps(row.StatusLink) ? Link(row.StatusLink!, status + OpensElsewhereMark) : status;
    }

    private const string OpensElsewhereMark = """ <span aria-hidden="true">↗</span>""";

    private static bool IsHttps(string? link) => link is not null && link.StartsWith(LinkPrefix, StringComparison.Ordinal);

    private static string Link(string link, string html) => $"""<a href="{Encode(link)}" target="_blank" rel="noopener">{html}</a>""";

    private static string Time(ListPanelRow row) =>
        ParseTime(row.Time) is { } time ? time.ToString("h:mm tt", CultureInfo.InvariantCulture) : "";

    private static DateOnly? ParseDate(string? date) =>
        DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;

    private static TimeOnly? ParseTime(string? time) =>
        TimeOnly.TryParseExact(time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;
}
