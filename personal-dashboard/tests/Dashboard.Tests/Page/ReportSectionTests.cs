using PersonalDashboard.Page;
using PersonalDashboard.Workspace;

namespace PersonalDashboard.Tests.Page;

public class ReportSectionTests
{
    private static readonly Report Weekly = new("2026-12-07", "Weekly reminders", "# Reminders\n- One");

    [Fact]
    public void No_report_renders_no_bell_and_no_dialog()
    {
        Assert.Equal("", ReportSection.Bell(null));
        Assert.Equal("", ReportSection.Dialog(null));
    }

    [Fact]
    public void Bell_names_the_report_and_starts_hidden_until_the_script_checks_dismissal()
    {
        var bell = ReportSection.Bell(Weekly);

        Assert.Contains("id=\"report-bell\"", bell);
        Assert.Contains("data-report=\"2026-12-07\"", bell);
        Assert.Contains("aria-label=\"Open Weekly reminders, 2026-12-07\"", bell);
        Assert.Contains(" hidden>", bell);
    }

    [Fact]
    public void Dialog_shows_the_title_the_report_and_snooze_and_dismiss()
    {
        var dialog = ReportSection.Dialog(Weekly);

        Assert.Contains("<dialog id=\"report\"", dialog);
        Assert.Contains("Weekly reminders <span class=\"muted\">2026-12-07</span>", dialog);
        Assert.Contains("<h3>Reminders</h3><ul><li>One</li></ul>", dialog);
        Assert.Contains(">Snooze</button>", dialog);
        Assert.Contains(">Dismiss</button>", dialog);
    }
}
