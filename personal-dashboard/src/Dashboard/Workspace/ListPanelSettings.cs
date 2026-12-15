namespace PersonalDashboard.Workspace;

public sealed record ListPanelSettings(string Feed, string Title, string Instructions = "", IReadOnlyList<string>? CountByStatus = null);
