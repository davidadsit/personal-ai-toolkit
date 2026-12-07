using PersonalDashboard.Workspace;
using static PersonalDashboard.Page.InlineMarkdown;

namespace PersonalDashboard.Page;

public static class ReportSection
{
    private const string BellIcon = """<svg viewBox="0 0 24 24" width="22" height="22" aria-hidden="true" focusable="false"><path fill="currentColor" d="M12 22a2.5 2.5 0 0 0 2.45-2h-4.9A2.5 2.5 0 0 0 12 22Zm7-6V11a7 7 0 0 0-5.5-6.84V3.5a1.5 1.5 0 0 0-3 0v.66A7 7 0 0 0 5 11v5l-2 2v1h18v-1l-2-2Z"/></svg>""";

    public static string Bell(Report? report) => report is null ? "" : $"""
        <button id="report-bell" type="button" data-report="{Encode(report.Id)}" title="Open {Encode(report.Title)} ({Encode(report.Id)})" aria-label="Open {Encode(report.Title)}, {Encode(report.Id)}" hidden>{BellIcon}</button>
        """;

    public static string Dialog(Report? report) => report is null ? "" : $"""
        <dialog id="report" aria-labelledby="report-title">
        <header class="report-header">
        <h2 id="report-title">{Encode(report.Title)} <span class="muted">{Encode(report.Id)}</span></h2>
        </header>
        <div class="report-body">{ReportMarkdown.ToHtml(report.Markdown)}</div>
        <footer class="report-actions">
        <button type="button" id="report-snooze" title="Close it for now. The bell keeps pulsing.">Snooze</button>
        <button type="button" id="report-dismiss" title="Done with this one. The bell hides until the next report, in this browser only.">Dismiss</button>
        </footer>
        </dialog>
        """;
}
