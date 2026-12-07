using System.Text;
using System.Text.RegularExpressions;

namespace PersonalDashboard.Page;

public static partial class ReportMarkdown
{
    private const int IndentPerLevel = 2;

    public static string ToHtml(string markdown)
    {
        var html = new StringBuilder();
        var paragraph = new List<string>();
        var openLists = new Stack<(int Level, string Tag)>();

        void CloseParagraph()
        {
            if (paragraph.Count == 0) return;
            html.Append("<p>").Append(InlineMarkdown.ToHtml(string.Join(" ", paragraph))).Append("</p>");
            paragraph.Clear();
        }

        void CloseListsAbove(int level)
        {
            while (openLists.Count > 0 && openLists.Peek().Level > level)
            {
                html.Append("</li></").Append(openLists.Pop().Tag).Append('>');
            }
        }

        foreach (var rawLine in markdown.Replace("\r\n", "\n").Split('\n'))
        {
            var line = rawLine.TrimEnd();
            var heading = Heading().Match(line);
            var item = ListItem().Match(line);
            if (line.Trim().Length == 0)
            {
                CloseParagraph();
                CloseListsAbove(-1);
            }
            else if (heading.Success)
            {
                CloseParagraph();
                CloseListsAbove(-1);
                var level = Math.Min(heading.Groups[1].Length + 2, 6);
                html.Append($"<h{level}>").Append(InlineMarkdown.ToHtml(heading.Groups[2].Value)).Append($"</h{level}>");
            }
            else if (item.Success)
            {
                CloseParagraph();
                var level = item.Groups[1].Length / IndentPerLevel;
                var tag = char.IsDigit(item.Groups[2].Value[0]) ? "ol" : "ul";
                CloseListsAbove(level);
                if (openLists.Count > 0 && openLists.Peek().Level == level)
                {
                    html.Append("</li>");
                }
                else
                {
                    openLists.Push((level, tag));
                    html.Append('<').Append(tag).Append('>');
                }
                html.Append("<li>").Append(InlineMarkdown.ToHtml(item.Groups[3].Value));
            }
            else if (openLists.Count > 0)
            {
                html.Append(' ').Append(InlineMarkdown.ToHtml(line.Trim()));
            }
            else
            {
                paragraph.Add(line.Trim());
            }
        }
        CloseParagraph();
        CloseListsAbove(-1);
        return html.ToString();
    }

    [GeneratedRegex(@"^(#{1,6})\s+(.*)$")]
    private static partial Regex Heading();

    [GeneratedRegex(@"^( *)([-*]|\d+\.)\s+(.*)$")]
    private static partial Regex ListItem();
}
