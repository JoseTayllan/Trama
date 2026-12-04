using System.Text.Json;
using Trama.Application.Storage;

namespace Trama.Infrastructure.Persistence;

public sealed class LocalAppearancePreferences : IAppearancePreferences
{
    private readonly string _directory;
    private readonly string _path;

    public LocalAppearancePreferences(string dataDirectory)
    {
        if (string.IsNullOrWhiteSpace(dataDirectory) || !Path.IsPathFullyQualified(dataDirectory))
            throw new ArgumentException("An absolute data directory is required.", nameof(dataDirectory));

        _directory = Path.GetFullPath(dataDirectory);
        _path = Path.Combine(_directory, "appearance.json");
    }

    public async Task<AppearancePalette?> ReadAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            await using var input = new FileStream(_path, FileMode.Open, FileAccess.Read,
                FileShare.Read | FileShare.Delete, bufferSize: 4096, useAsync: true);
            var palette = await JsonSerializer.DeserializeAsync<AppearancePalette>(input, cancellationToken: cancellationToken);
            return Normalize(palette);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException or JsonException)
        {
            return null;
        }
    }

    public async Task SaveAsync(AppearancePalette palette, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = Normalize(palette)
            ?? throw new ArgumentException("All colors must use the #RRGGBB format.", nameof(palette));

        Directory.CreateDirectory(_directory);
        var temporaryPath = Path.Combine(_directory, $".appearance-{Guid.NewGuid():N}.tmp");
        var temporaryCreated = false;
        try
        {
            await using (var output = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, bufferSize: 4096, useAsync: true))
            {
                temporaryCreated = true;
                await JsonSerializer.SerializeAsync(output, normalized, cancellationToken: cancellationToken);
                await output.FlushAsync(cancellationToken);
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, _path, overwrite: true);
            temporaryCreated = false;
        }
        finally
        {
            if (temporaryCreated) TryDeleteTemporaryFile(temporaryPath);
        }
    }

    public Task ResetAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            File.Delete(_path);
        }
        catch (DirectoryNotFoundException)
        {
            // An uninitialized directory already uses the default palette.
        }

        return Task.CompletedTask;
    }

    private static AppearancePalette? Normalize(AppearancePalette? palette)
    {
        if (palette is null || !IsRgb(palette.Background) || !IsRgb(palette.Surface) ||
            !IsRgb(palette.Text) || !IsRgb(palette.Accent))
            return null;

        var advanced = palette.Advanced;
        if (advanced is not null && !HasValidAdvancedColors(advanced))
            return null;

        return new AppearancePalette(palette.Background.ToUpperInvariant(), palette.Surface.ToUpperInvariant(),
            palette.Text.ToUpperInvariant(), palette.Accent.ToUpperInvariant())
        {
            Advanced = advanced is null ? null : NormalizeAdvanced(advanced)
        };
    }

    private static bool HasValidAdvancedColors(AppearanceAdvancedColors colors) =>
        IsOptionalRgb(colors.Sidebar) && IsOptionalRgb(colors.Input) && IsOptionalRgb(colors.Border) &&
        IsOptionalRgb(colors.SecondaryText) && IsOptionalRgb(colors.NotebookPaper) &&
        IsOptionalRgb(colors.NotebookMargin) && IsOptionalRgb(colors.Success) && IsOptionalRgb(colors.Error);

    private static AppearanceAdvancedColors NormalizeAdvanced(AppearanceAdvancedColors colors) => colors with
    {
        Sidebar = colors.Sidebar?.ToUpperInvariant(),
        Input = colors.Input?.ToUpperInvariant(),
        Border = colors.Border?.ToUpperInvariant(),
        SecondaryText = colors.SecondaryText?.ToUpperInvariant(),
        NotebookPaper = colors.NotebookPaper?.ToUpperInvariant(),
        NotebookMargin = colors.NotebookMargin?.ToUpperInvariant(),
        Success = colors.Success?.ToUpperInvariant(),
        Error = colors.Error?.ToUpperInvariant()
    };

    private static bool IsOptionalRgb(string? color) => color is null || IsRgb(color);

    private static bool IsRgb(string? color) =>
        color is { Length: 7 } && color[0] == '#' && color.Skip(1).All(char.IsAsciiHexDigit);

    private static void TryDeleteTemporaryFile(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Cleanup must not hide the failure that prevented saving the preference.
        }
    }
}
