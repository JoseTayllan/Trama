using Trama.Application.Storage;
using Trama.Infrastructure.Persistence;

namespace Trama.IntegrationTests.Knowledge;

public sealed class AppearancePreferencesTests
{
    private static readonly AppearancePalette Palette = new("#122031", "#263849", "#EAF2FA", "#71D9C4");
    private static readonly AppearancePalette Alternative = new("#152538", "#2A3A4F", "#EDF3FA", "#72DACA");

    [Fact]
    public async Task EmptyProfile_UsesTheDefaultWithoutCreatingAFile()
    {
        using var root = new NotebookTestWorkspace();
        var preferences = Open(root);

        Assert.Null(await preferences.ReadAsync());
        Assert.False(File.Exists(FilePath(root)));
    }

    [Fact]
    public async Task Save_ReloadsThePaletteInANewInstanceAndNormalizesHexCase()
    {
        using var root = new NotebookTestWorkspace();
        await Open(root).SaveAsync(Palette with { Accent = "#71d9c4" });

        Assert.Equal(Palette, await Open(root).ReadAsync());
    }

    [Fact]
    public async Task Save_ReplacesAPreviousPalette()
    {
        using var root = new NotebookTestWorkspace();
        await Open(root).SaveAsync(Palette);
        await Open(root).SaveAsync(Alternative);

        Assert.Equal(Alternative, await Open(root).ReadAsync());
    }

    [Theory]
    [InlineData("blue")]
    [InlineData("#71D")]
    [InlineData("#FF71D9C4")]
    [InlineData("#71DZC4")]
    public async Task InvalidColor_IsRejectedWithoutChangingTheSavedPalette(string invalid)
    {
        using var root = new NotebookTestWorkspace();
        var preferences = Open(root);
        await preferences.SaveAsync(Palette);
        var before = await File.ReadAllBytesAsync(FilePath(root));

        await Assert.ThrowsAnyAsync<ArgumentException>(() => preferences.SaveAsync(Alternative with { Accent = invalid }));

        Assert.Equal(before, await File.ReadAllBytesAsync(FilePath(root)));
        Assert.Equal(Palette, await Open(root).ReadAsync());
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{}")]
    public async Task BrokenFile_FallsBackToDefaultAndCanBeReplaced(string invalid)
    {
        using var root = new NotebookTestWorkspace();
        await File.WriteAllTextAsync(FilePath(root), invalid);
        var preferences = Open(root);

        Assert.Null(await preferences.ReadAsync());
        await preferences.SaveAsync(Palette);
        Assert.Equal(Palette, await Open(root).ReadAsync());
    }

    [Fact]
    public async Task Reset_IsIdempotentAndPreservesTheDatabase()
    {
        using var root = new NotebookTestWorkspace();
        var database = Path.Combine(root.DirectoryPath, "trama.db");
        await File.WriteAllTextAsync(database, "Arquivo fictício");
        await Open(root).SaveAsync(Palette);

        await Open(root).ResetAsync();
        await Open(root).ResetAsync();

        Assert.Null(await Open(root).ReadAsync());
        Assert.False(File.Exists(FilePath(root)));
        Assert.Equal("Arquivo fictício", await File.ReadAllTextAsync(database));
    }

    [Fact]
    public async Task Profiles_HaveIndependentPreferences()
    {
        using var first = new NotebookTestWorkspace();
        using var second = new NotebookTestWorkspace();
        await Open(first).SaveAsync(Palette);

        Assert.Null(await Open(second).ReadAsync());
        await Open(second).SaveAsync(Alternative);
        await Open(first).ResetAsync();

        Assert.Equal(Alternative, await Open(second).ReadAsync());
    }

    [Fact]
    public async Task Cancellation_LeavesThePreviousPreferenceIntact()
    {
        using var root = new NotebookTestWorkspace();
        var preferences = Open(root);
        await preferences.SaveAsync(Palette);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => preferences.ReadAsync(cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => preferences.SaveAsync(Alternative, cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => preferences.ResetAsync(cancellation.Token));
        Assert.Equal(Palette, await Open(root).ReadAsync());
    }

    private static string FilePath(NotebookTestWorkspace root) => Path.Combine(root.DirectoryPath, "appearance.json");

    private static IAppearancePreferences Open(NotebookTestWorkspace root)
    {
        // Keep the RED suite compilable while the local adapter is absent.
        var type = typeof(LocalDatabase).Assembly.GetType("Trama.Infrastructure.Persistence.LocalAppearancePreferences");
        Assert.NotNull(type);
        return Assert.IsAssignableFrom<IAppearancePreferences>(Activator.CreateInstance(type, root.DirectoryPath));
    }
}
