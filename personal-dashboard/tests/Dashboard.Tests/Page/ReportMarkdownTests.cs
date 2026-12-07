using PersonalDashboard.Page;

namespace PersonalDashboard.Tests.Page;

public class ReportMarkdownTests
{
    [Fact]
    public void Headings_move_down_two_levels_under_the_dialog_heading()
    {
        Assert.Equal("<h3>Reminders</h3><h4>Overdue</h4>", ReportMarkdown.ToHtml("# Reminders\n\n## Overdue"));
    }

    [Fact]
    public void Nested_bullets_become_nested_lists()
    {
        var html = ReportMarkdown.ToHtml("- **R1.** First\n  - detail\n- Second");

        Assert.Equal("<ul><li><strong>R1.</strong> First<ul><li>detail</li></ul></li><li>Second</li></ul>", html);
    }

    [Fact]
    public void Numbered_items_become_an_ordered_list()
    {
        Assert.Equal("<ol><li>One</li><li>Two</li></ol>", ReportMarkdown.ToHtml("1. One\n2. Two"));
    }

    [Fact]
    public void Consecutive_lines_join_into_one_paragraph()
    {
        Assert.Equal("<p>One line and the next.</p><p>New</p>", ReportMarkdown.ToHtml("One line\nand the next.\n\nNew"));
    }

    [Fact]
    public void Html_is_encoded_and_only_code_and_bold_become_markup()
    {
        Assert.Equal("<p>&lt;script&gt; <code>a&lt;b</code> <strong>x</strong> [link](https://example.com)</p>",
            ReportMarkdown.ToHtml("<script> `a<b` **x** [link](https://example.com)"));
    }
}
