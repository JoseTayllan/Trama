namespace Trama.Application.Storage;

public sealed record AppearancePalette(string Background, string Surface, string Text, string Accent)
{
    public AppearanceAdvancedColors? Advanced { get; init; }
}

public sealed record AppearanceAdvancedColors
{
    public string? Sidebar { get; init; }
    public string? Input { get; init; }
    public string? Border { get; init; }
    public string? SecondaryText { get; init; }
    public string? NotebookPaper { get; init; }
    public string? NotebookMargin { get; init; }
    public string? Success { get; init; }
    public string? Error { get; init; }
}

public interface IAppearancePreferences
{
    Task<AppearancePalette?> ReadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppearancePalette palette, CancellationToken cancellationToken = default);
    Task ResetAsync(CancellationToken cancellationToken = default);
}
