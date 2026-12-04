using Trama.Application.Storage;
using Trama.Desktop.ViewModels;

namespace Trama.IntegrationTests.Knowledge;

public sealed class AppearanceEditorTests
{
    private static readonly AppearancePalette Defaults = new("#0B111B", "#131D2B", "#EDF3FA", "#74E4D2")
    {
        Advanced = new AppearanceAdvancedColors
        {
            Sidebar = "#0E1520",
            Input = "#0F1825",
            Border = "#2A3A4F",
            SecondaryText = "#ACBCD0",
            NotebookPaper = "#101A26",
            NotebookMargin = "#2E5655",
            Success = "#8BE1BB",
            Error = "#FFB4AB"
        }
    };

    private static readonly AppearancePalette Saved = new("#18283A", "#213447", "#EEF2F8", "#88DAD0")
    {
        Advanced = new AppearanceAdvancedColors { Border = "#42566A" }
    };

    [Fact]
    public async Task NewProfile_ShowsTheDefaultPaletteWithoutWriting()
    {
        var preferences = new Preferences();
        var editor = Open(preferences);

        Assert.True(await RunAsync(editor, "LoadAsync"));

        Assert.Equal(Defaults, Read<AppearancePalette>(editor, "Preview"));
        Assert.Empty(preferences.Writes);
    }

    [Fact]
    public async Task ExistingPalette_PreviewsSavedOverridesTogetherWithDefaults()
    {
        var preferences = new Preferences(Saved);
        var editor = await LoadAsync(preferences);

        Assert.Equal(Saved, Read<AppearancePalette>(editor, "Draft"));
        Assert.Equal(Saved with { Advanced = Defaults.Advanced! with { Border = "#42566A" } },
            Read<AppearancePalette>(editor, "Preview"));
        Assert.Empty(preferences.Writes);
    }

    [Fact]
    public async Task EditingChangesThePreviewAndKeepsTheSavedPalette()
    {
        var preferences = new Preferences(Saved);
        var editor = await LoadAsync(preferences);
        var draft = Saved with { Accent = "#7BC4EF", Advanced = Saved.Advanced! with { NotebookPaper = "#202F41" } };

        SetDraft(editor, draft);

        var preview = Read<AppearancePalette>(editor, "Preview");
        Assert.Equal("#7BC4EF", preview.Accent);
        Assert.Equal("#202F41", preview.Advanced?.NotebookPaper);
        Assert.Equal("#42566A", preview.Advanced?.Border);
        Assert.Equal(Saved, preferences.Value);
        Assert.Empty(preferences.Writes);
    }

    [Fact]
    public async Task InvalidHex_PreservesTheLastValidPreviewAndBlocksApply()
    {
        var preferences = new Preferences(Saved);
        var editor = await LoadAsync(preferences);
        SetDraft(editor, Saved with { Accent = "#7BC4EF" });
        var lastValid = Read<AppearancePalette>(editor, "Preview");

        SetDraft(editor, Saved with { Accent = "#7B" });

        Assert.False(Read<bool>(editor, "CanApply"));
        Assert.Equal(lastValid, Read<AppearancePalette>(editor, "Preview"));
        Assert.False(await RunAsync(editor, "ApplyAsync"));
        Assert.Equal(Saved, preferences.Value);
        Assert.Empty(preferences.Writes);
    }

    [Fact]
    public async Task Apply_SavesAllChangesWithTheOtherAdvancedSlotsStillOptional()
    {
        var preferences = new Preferences(Saved);
        var editor = await LoadAsync(preferences);
        var draft = Saved with { Accent = "#7BC4EF", Advanced = new AppearanceAdvancedColors { Error = "#FFC4BC" } };
        SetDraft(editor, draft);

        Assert.True(await RunAsync(editor, "ApplyAsync"));

        Assert.Equal("save", Assert.Single(preferences.Writes));
        Assert.Equal(draft, preferences.Value);
        Assert.Equal("#FFC4BC", Read<AppearancePalette>(editor, "Preview").Advanced?.Error);
        Assert.False(Read<bool>(editor, "CanApply"));
    }

    [Fact]
    public async Task Cancel_DiscardsTheDraftWithoutWriting()
    {
        var preferences = new Preferences(Saved);
        var editor = await LoadAsync(preferences);
        var applied = Read<AppearancePalette>(editor, "Preview");
        SetDraft(editor, Saved with { Background = "#293E53" });

        Run(editor, "Cancel");

        Assert.Equal(Saved, Read<AppearancePalette>(editor, "Draft"));
        Assert.Equal(applied, Read<AppearancePalette>(editor, "Preview"));
        Assert.Empty(preferences.Writes);
        Assert.False(Read<bool>(editor, "CanApply"));
    }

    [Fact]
    public async Task RestoreThenCancel_PreservesTheOldPalette()
    {
        var preferences = new Preferences(Saved);
        var editor = await LoadAsync(preferences);

        Run(editor, "RestoreDefaults");

        Assert.Equal(Defaults, Read<AppearancePalette>(editor, "Preview"));
        Assert.True(Read<bool>(editor, "CanApply"));
        Assert.Equal(Saved, preferences.Value);
        Assert.Empty(preferences.Writes);

        Run(editor, "Cancel");
        Assert.Equal(Saved, Read<AppearancePalette>(editor, "Draft"));
        Assert.Empty(preferences.Writes);
    }

    [Fact]
    public async Task RestoreThenApply_RemovesTheCustomPreference()
    {
        var preferences = new Preferences(Saved);
        var editor = await LoadAsync(preferences);
        Run(editor, "RestoreDefaults");

        Assert.True(await RunAsync(editor, "ApplyAsync"));

        Assert.Equal("reset", Assert.Single(preferences.Writes));
        Assert.Null(preferences.Value);
        Assert.Equal(Defaults, Read<AppearancePalette>(editor, "Preview"));
        Assert.False(Read<bool>(editor, "CanApply"));
    }

    [Fact]
    public async Task EditingAfterRestore_SavesTheEditedPalette()
    {
        var preferences = new Preferences(Saved);
        var editor = await LoadAsync(preferences);
        Run(editor, "RestoreDefaults");
        var updated = Read<AppearancePalette>(editor, "Draft") with { Accent = "#A1D9E9" };
        SetDraft(editor, updated);

        Assert.True(await RunAsync(editor, "ApplyAsync"));

        Assert.Equal("save", Assert.Single(preferences.Writes));
        Assert.Equal(updated, preferences.Value);
    }

    [Fact]
    public async Task FailedApply_KeepsTheDraftAndCanBeRetried()
    {
        var preferences = new Preferences(Saved) { FailWrite = true };
        var editor = await LoadAsync(preferences);
        var draft = Saved with { Accent = "#A1D9E9" };
        SetDraft(editor, draft);

        Assert.False(await RunAsync(editor, "ApplyAsync"));

        Assert.Equal(draft, Read<AppearancePalette>(editor, "Draft"));
        Assert.Equal(Saved, preferences.Value);
        Assert.False(string.IsNullOrWhiteSpace(Read<string>(editor, "ErrorMessage")));
        Assert.True(Read<bool>(editor, "CanApply"));
        preferences.FailWrite = false;
        Assert.True(await RunAsync(editor, "ApplyAsync"));
        Assert.Equal(draft, preferences.Value);
    }

    [Fact]
    public async Task ApplyInProgress_DoesNotAllowASecondWrite()
    {
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var preferences = new Preferences(Saved) { WaitBeforeWrite = pending.Task };
        var editor = await LoadAsync(preferences);
        SetDraft(editor, Saved with { Accent = "#A1D9E9" });

        var first = RunAsync(editor, "ApplyAsync");
        try
        {
            Assert.True(Read<bool>(editor, "IsBusy"));
            Assert.False(Read<bool>(editor, "CanApply"));
            Assert.False(await RunAsync(editor, "ApplyAsync"));
            Assert.Equal("save", Assert.Single(preferences.Writes));
        }
        finally
        {
            pending.SetResult();
            await first;
        }
        Assert.True(await first);
        Assert.False(Read<bool>(editor, "IsBusy"));
    }

    [Fact]
    public async Task LoadFailure_ShowsAnErrorAndLeavesTheDefaultPreviewAvailable()
    {
        var preferences = new Preferences(Saved) { FailRead = true };
        var editor = Open(preferences);

        Assert.False(await RunAsync(editor, "LoadAsync"));

        Assert.Equal(Defaults, Read<AppearancePalette>(editor, "Preview"));
        Assert.False(string.IsNullOrWhiteSpace(Read<string>(editor, "ErrorMessage")));
        Assert.Empty(preferences.Writes);
    }

    private static async Task<object> LoadAsync(Preferences preferences)
    {
        var editor = Open(preferences);
        Assert.True(await RunAsync(editor, "LoadAsync"));
        return editor;
    }

    private static object Open(IAppearancePreferences preferences)
    {
        // Discover the proposed view model so these cases compile before it exists.
        var type = typeof(LibraryViewModel).Assembly.GetType("Trama.Desktop.ViewModels.AppearanceEditorViewModel");
        Assert.NotNull(type);
        var editor = Activator.CreateInstance(type, preferences, Defaults);
        Assert.NotNull(editor);
        return editor;
    }

    private static Task<bool> RunAsync(object editor, string name) => Assert.IsAssignableFrom<Task<bool>>(Run(editor, name));

    private static object? Run(object editor, string name)
    {
        var method = editor.GetType().GetMethod(name, Type.EmptyTypes);
        Assert.NotNull(method);
        return method.Invoke(editor, null);
    }

    private static T Read<T>(object editor, string name) => Assert.IsType<T>(Property(editor, name).GetValue(editor));

    private static void SetDraft(object editor, AppearancePalette draft) => Property(editor, "Draft").SetValue(editor, draft);

    private static System.Reflection.PropertyInfo Property(object editor, string name)
    {
        var property = editor.GetType().GetProperty(name);
        Assert.NotNull(property);
        return property;
    }

    private sealed class Preferences(AppearancePalette? initial = null) : IAppearancePreferences
    {
        public AppearancePalette? Value { get; private set; } = initial;
        public List<string> Writes { get; } = [];
        public bool FailWrite { get; set; }
        public bool FailRead { get; init; }
        public Task WaitBeforeWrite { get; init; } = Task.CompletedTask;

        public Task<AppearancePalette?> ReadAsync(CancellationToken cancellationToken = default) =>
            FailRead ? Task.FromException<AppearancePalette?>(new IOException("Leitura simulada")) : Task.FromResult(Value);

        public async Task SaveAsync(AppearancePalette palette, CancellationToken cancellationToken = default)
        {
            Writes.Add("save");
            await WaitBeforeWrite.WaitAsync(cancellationToken);
            if (FailWrite) throw new IOException("Gravação simulada");
            Value = palette;
        }

        public Task ResetAsync(CancellationToken cancellationToken = default)
        {
            Writes.Add("reset");
            Value = null;
            return Task.CompletedTask;
        }
    }
}
