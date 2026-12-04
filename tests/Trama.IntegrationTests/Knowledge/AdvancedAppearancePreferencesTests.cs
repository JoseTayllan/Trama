using Trama.Application.Storage;
using Trama.Infrastructure.Persistence;

namespace Trama.IntegrationTests.Knowledge;

public sealed class AdvancedAppearancePreferencesTests
{
    private static readonly AppearancePalette Basic = new("#18283A", "#213447", "#EEF2F8", "#88DAD0");
    private static readonly AppearanceAdvancedColors Advanced = new()
    {
        Sidebar = "#1A2B3C",
        Input = "#223344",
        Border = "#42566A",
        SecondaryText = "#C3D4E5",
        NotebookPaper = "#2A3B4C",
        NotebookMargin = "#607A89",
        Success = "#8FE2B2",
        Error = "#FFC4BC"
    };

    [Fact]
    public async Task AllEightAdvancedColors_AreNormalizedAndExposedAfterReopening()
    {
        using var profile = new NotebookTestWorkspace();
        var proposed = Basic with
        {
            Advanced = new AppearanceAdvancedColors
            {
                Sidebar = "#1a2b3c",
                Input = "#223344",
                Border = "#42566a",
                SecondaryText = "#c3d4e5",
                NotebookPaper = "#2a3b4c",
                NotebookMargin = "#607a89",
                Success = "#8fe2b2",
                Error = "#ffc4bc"
            }
        };
        await Open(profile).SaveAsync(proposed);

        Assert.Equal(Basic with { Advanced = Advanced }, await Open(profile).ReadAsync());
    }

    [Fact]
    public async Task PartialPalette_PreservesOnlyTheChosenOverrides()
    {
        using var profile = new NotebookTestWorkspace();
        var custom = Basic with { Advanced = new AppearanceAdvancedColors { Border = "#42566A" } };

        await Open(profile).SaveAsync(custom);

        Assert.Equal(custom, await Open(profile).ReadAsync());
    }

    [Fact]
    public async Task FourColorFile_FromThePreviousVersionRemainsReadable()
    {
        using var profile = new NotebookTestWorkspace();
        await File.WriteAllTextAsync(FilePath(profile), """
            {"Background":"#18283A","Surface":"#213447","Text":"#EEF2F8","Accent":"#88DAD0"}
            """);

        var result = await Open(profile).ReadAsync();

        Assert.Equal(Basic, result);
        Assert.Null(result!.Advanced);
    }

    [Fact]
    public async Task AdvancedFile_UsesTheSameShapeBeforeAndAfterLoading()
    {
        using var profile = new NotebookTestWorkspace();
        await File.WriteAllTextAsync(FilePath(profile), """
            {"Background":"#18283A","Surface":"#213447","Text":"#EEF2F8","Accent":"#88DAD0",
             "Advanced":{"NotebookMargin":"#607a89","Success":"#8fe2b2"}}
            """);

        var result = await Open(profile).ReadAsync();

        Assert.Equal(Basic with { Advanced = new AppearanceAdvancedColors { NotebookMargin = "#607A89", Success = "#8FE2B2" } }, result);
    }

    [Theory]
    [InlineData(nameof(AppearanceAdvancedColors.Sidebar))]
    [InlineData(nameof(AppearanceAdvancedColors.Input))]
    [InlineData(nameof(AppearanceAdvancedColors.Border))]
    [InlineData(nameof(AppearanceAdvancedColors.SecondaryText))]
    [InlineData(nameof(AppearanceAdvancedColors.NotebookPaper))]
    [InlineData(nameof(AppearanceAdvancedColors.NotebookMargin))]
    [InlineData(nameof(AppearanceAdvancedColors.Success))]
    [InlineData(nameof(AppearanceAdvancedColors.Error))]
    public async Task InvalidAdvancedColor_RejectsTheSaveAndPreservesThePreviousFile(string slot)
    {
        using var profile = new NotebookTestWorkspace();
        var preferences = Open(profile);
        await preferences.SaveAsync(Basic);
        var before = await File.ReadAllBytesAsync(FilePath(profile));
        var invalid = WithInvalidColor(slot);

        await Assert.ThrowsAnyAsync<ArgumentException>(() => preferences.SaveAsync(Basic with { Advanced = invalid }));

        Assert.Equal(before, await File.ReadAllBytesAsync(FilePath(profile)));
        Assert.Equal(Basic, await preferences.ReadAsync());
    }

    [Fact]
    public async Task InvalidAdvancedFile_FallsBackToTheDefaultPalette()
    {
        using var profile = new NotebookTestWorkspace();
        await File.WriteAllTextAsync(FilePath(profile), """
            {"Background":"#18283A","Surface":"#213447","Text":"#EEF2F8","Accent":"#88DAD0",
             "Advanced":{"Border":"blue"}}
            """);

        Assert.Null(await Open(profile).ReadAsync());
    }

    [Fact]
    public async Task ClearingAnOverride_LeavesTheOtherAdvancedColorsIntact()
    {
        using var profile = new NotebookTestWorkspace();
        var preferences = Open(profile);
        await preferences.SaveAsync(Basic with { Advanced = Advanced });
        var updated = Basic with { Advanced = Advanced with { Sidebar = null } };

        await preferences.SaveAsync(updated);

        Assert.Equal(updated, await Open(profile).ReadAsync());
    }

    [Fact]
    public async Task Reset_RemovesTheWholeAdvancedPalette()
    {
        using var profile = new NotebookTestWorkspace();
        var preferences = Open(profile);
        await preferences.SaveAsync(Basic with { Advanced = Advanced });

        await preferences.ResetAsync();

        Assert.Null(await Open(profile).ReadAsync());
        Assert.False(File.Exists(FilePath(profile)));
    }

    private static AppearanceAdvancedColors WithInvalidColor(string slot)
    {
        const string invalid = "#123";
        return slot switch
        {
            nameof(AppearanceAdvancedColors.Sidebar) => Advanced with { Sidebar = invalid },
            nameof(AppearanceAdvancedColors.Input) => Advanced with { Input = invalid },
            nameof(AppearanceAdvancedColors.Border) => Advanced with { Border = invalid },
            nameof(AppearanceAdvancedColors.SecondaryText) => Advanced with { SecondaryText = invalid },
            nameof(AppearanceAdvancedColors.NotebookPaper) => Advanced with { NotebookPaper = invalid },
            nameof(AppearanceAdvancedColors.NotebookMargin) => Advanced with { NotebookMargin = invalid },
            nameof(AppearanceAdvancedColors.Success) => Advanced with { Success = invalid },
            nameof(AppearanceAdvancedColors.Error) => Advanced with { Error = invalid },
            _ => throw new ArgumentOutOfRangeException(nameof(slot))
        };
    }

    private static string FilePath(NotebookTestWorkspace profile) => Path.Combine(profile.DirectoryPath, "appearance.json");

    private static IAppearancePreferences Open(NotebookTestWorkspace profile) => new LocalAppearancePreferences(profile.DirectoryPath);
}
