using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Trama.Application.Storage;
using Trama.Desktop;
using Trama.Desktop.ViewModels;
using Trama.Desktop.Views;
using Trama.Infrastructure.Persistence;

namespace Trama.IntegrationTests.Knowledge;

public sealed class AppearanceUiTests
{
    private const string DefaultBackground = "#0B111B";
    private const string CustomBackground = "#18283A";
    private static readonly AppearancePalette Custom = new(CustomBackground, "#213447", "#EEF2F8", "#88DAD0");

    [AvaloniaFact]
    public async Task RealStartup_OpensAppearanceFromTheShell()
    {
        using var root = new NotebookTestWorkspace();
        using var session = await Session.StartAsync(root);

        var dialog = await session.OpenAppearanceAsync();

        Assert.Equal("Aparência", dialog.Title);
        Assert.Equal(DefaultBackground, Field(dialog, "AppearanceBackgroundInput").Text);
        Assert.Equal("#131D2B", Field(dialog, "AppearanceSurfaceInput").Text);
        Assert.Equal("#EDF3FA", Field(dialog, "AppearanceTextInput").Text);
        Assert.Equal("#74E4D2", Field(dialog, "AppearanceAccentInput").Text);
        Assert.False(Find<Button>(dialog, "AppearanceApplyButton").IsEffectivelyEnabled);
    }

    [AvaloniaFact]
    public async Task AdvancedTab_ShowsAllEightEditableColors()
    {
        using var root = new NotebookTestWorkspace();
        using var session = await Session.StartAsync(root);
        var dialog = await session.OpenAppearanceAsync();

        await OpenAdvancedAsync(dialog);

        foreach (var name in new[] { "Sidebar", "Input", "Border", "SecondaryText", "NotebookPaper", "NotebookMargin", "Success", "Error" })
        {
            var field = Field(dialog, $"Appearance{name}Input");
            Assert.True(field.IsEffectivelyVisible);
            Assert.False(field.IsReadOnly);
            Assert.StartsWith("#", field.Text);
        }
    }

    [AvaloniaFact]
    public async Task EditingChangesOnlyThePreviewUntilApply()
    {
        using var root = new NotebookTestWorkspace();
        using var session = await Session.StartAsync(root);
        var dialog = await session.OpenAppearanceAsync();

        Field(dialog, "AppearanceBackgroundInput").Text = CustomBackground;
        var preview = Find<Border>(dialog, "AppearancePreview");
        await UntilAsync(() => MatchesColor(preview.Background, CustomBackground));

        Assert.True(MatchesColor(session.Window.Background, DefaultBackground));
        Assert.Null(await session.Preferences.ReadAsync());
    }

    [AvaloniaFact]
    public async Task Cancel_PreservesTheSavedPaletteAndTheWindow()
    {
        using var root = new NotebookTestWorkspace();
        await Preferences(root).SaveAsync(Custom);
        using var session = await Session.StartAsync(root);
        var dialog = await session.OpenAppearanceAsync();

        Field(dialog, "AppearanceBackgroundInput").Text = "#162233";
        Click(Find<Button>(dialog, "AppearanceCancelButton"));
        await UntilAsync(() => !dialog.IsVisible);

        Assert.True(MatchesColor(session.Window.Background, CustomBackground));
        Assert.Equal(Custom, await session.Preferences.ReadAsync());
    }

    [AvaloniaFact]
    public async Task InvalidColor_DisablesApplyAndKeepsTheLastPreview()
    {
        using var root = new NotebookTestWorkspace();
        using var session = await Session.StartAsync(root);
        var dialog = await session.OpenAppearanceAsync();
        var field = Field(dialog, "AppearanceBackgroundInput");
        var preview = Find<Border>(dialog, "AppearancePreview");

        field.Text = CustomBackground;
        await UntilAsync(() => MatchesColor(preview.Background, CustomBackground));
        field.Text = "#18";
        Dispatcher.UIThread.RunJobs();

        Assert.False(Find<Button>(dialog, "AppearanceApplyButton").IsEffectivelyEnabled);
        Assert.True(MatchesColor(preview.Background, CustomBackground));
        Assert.Null(await session.Preferences.ReadAsync());
    }

    [AvaloniaFact]
    public async Task Apply_SavesForTheProfileAndRecolorsTheOpenWindow()
    {
        using var root = new NotebookTestWorkspace();
        using var session = await Session.StartAsync(root);
        var dialog = await session.OpenAppearanceAsync();

        Field(dialog, "AppearanceBackgroundInput").Text = CustomBackground;
        Click(Find<Button>(dialog, "AppearanceApplyButton"));
        await UntilAsync(() => !dialog.IsVisible && MatchesColor(session.Window.Background, CustomBackground));

        Assert.Equal(CustomBackground, (await session.Preferences.ReadAsync())?.Background);
    }

    [AvaloniaFact]
    public async Task RealStartup_UsesTheSavedPaletteAndAnIndependentProfileKeepsItsDefault()
    {
        using var customProfile = new NotebookTestWorkspace();
        using var defaultProfile = new NotebookTestWorkspace();
        await Preferences(customProfile).SaveAsync(Custom);
        using var custom = await Session.StartAsync(customProfile);
        using var standard = await Session.StartAsync(defaultProfile);

        Assert.True(MatchesColor(custom.Window.Background, CustomBackground));
        Assert.True(MatchesColor(standard.Window.Background, DefaultBackground));
    }

    [AvaloniaFact]
    public async Task RestoreDefaults_PreviewsFirstAndRemovesThePreferenceOnlyOnApply()
    {
        using var root = new NotebookTestWorkspace();
        await Preferences(root).SaveAsync(Custom);
        using var session = await Session.StartAsync(root);
        var dialog = await session.OpenAppearanceAsync();

        Click(Find<Button>(dialog, "AppearanceResetButton"));
        await UntilAsync(() => MatchesColor(Find<Border>(dialog, "AppearancePreview").Background, DefaultBackground));
        Assert.True(MatchesColor(session.Window.Background, CustomBackground));
        Assert.Equal(Custom, await session.Preferences.ReadAsync());

        Click(Find<Button>(dialog, "AppearanceApplyButton"));
        await UntilAsync(() => !dialog.IsVisible && MatchesColor(session.Window.Background, DefaultBackground));

        Assert.Null(await session.Preferences.ReadAsync());
    }

    [AvaloniaFact]
    public async Task AdvancedColors_AreSavedAndUpdateTheControlsInTheExistingShell()
    {
        using var root = new NotebookTestWorkspace();
        using var session = await Session.StartAsync(root);
        Click(Find<Button>(session.Window, "AgendaNavigationButton"));
        var originalInput = Find<TextBox>(session.Window, "AgendaTitleInput");
        var dialog = await session.OpenAppearanceAsync();
        await OpenAdvancedAsync(dialog);

        Field(dialog, "AppearanceInputInput").Text = "#293E53";
        Click(Find<Button>(dialog, "AppearanceApplyButton"));
        await UntilAsync(() => !dialog.IsVisible && MatchesColor(originalInput.Background, "#293E53"));

        Assert.Same(originalInput, Find<TextBox>(session.Window, "AgendaTitleInput"));
        Assert.Equal("#293E53", (await session.Preferences.ReadAsync())?.Advanced?.Input);
    }

    [AvaloniaTheory]
    [InlineData(860)]
    [InlineData(1440)]
    public async Task Dialog_FitsTheOwnerAndKeepsActionsVisible(int width)
    {
        using var root = new NotebookTestWorkspace();
        using var session = await Session.StartAsync(root, width);
        var dialog = await session.OpenAppearanceAsync();
        await OpenAdvancedAsync(dialog);

        Assert.InRange(dialog.Bounds.Width, 1, session.Window.Bounds.Width);
        Assert.InRange(dialog.Bounds.Height, 1, session.Window.Bounds.Height);
        Assert.True(Find<Button>(dialog, "AppearanceApplyButton").IsEffectivelyVisible);
        Assert.True(Find<Button>(dialog, "AppearanceCancelButton").IsEffectivelyVisible);
        Assert.True(Find<Button>(dialog, "AppearanceResetButton").IsEffectivelyVisible);
    }

    private static LocalAppearancePreferences Preferences(NotebookTestWorkspace root) => new(root.DirectoryPath);

    private static bool MatchesColor(IBrush? brush, string hex) =>
        brush is ISolidColorBrush solid && solid.Color == Color.Parse(hex);

    private static TextBox Field(Window window, string name) => Find<TextBox>(window, name);

    private static async Task OpenAdvancedAsync(Window dialog)
    {
        Find<TabControl>(dialog, "AppearanceTabs").SelectedIndex = 1;
        await UntilAsync(() => dialog.GetVisualDescendants().OfType<TextBox>()
            .Any(field => field.Name == "AppearanceSidebarInput" && field.IsEffectivelyVisible));
    }

    private static T Find<T>(Control root, string name) where T : Control =>
        Assert.Single(root.GetVisualDescendants().OfType<T>(), control => control.Name == name && control.IsEffectivelyVisible);

    private static void Click(Button button)
    {
        Assert.True(button.IsEffectivelyEnabled);
        if (button.Command is { } command)
        {
            Assert.True(command.CanExecute(button.CommandParameter));
            command.Execute(button.CommandParameter);
        }
        else button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        Dispatcher.UIThread.RunJobs();
    }

    private static async Task UntilAsync(Func<bool> ready)
    {
        var timer = Stopwatch.StartNew();
        while (true)
        {
            Dispatcher.UIThread.RunJobs();
            if (ready()) return;
            Assert.True(timer.Elapsed < TimeSpan.FromSeconds(15), "A janela de Aparência não chegou ao estado esperado.");
            await Task.Delay(10);
        }
    }

    private sealed class Session(NotebookTestWorkspace root) : IDisposable
    {
        private readonly ClassicDesktopStyleApplicationLifetime _lifetime = new() { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        public MainWindow Window => Assert.IsType<MainWindow>(_lifetime.MainWindow);
        public LocalAppearancePreferences Preferences => AppearanceUiTests.Preferences(root);

        public static async Task<Session> StartAsync(NotebookTestWorkspace root, int width = 1440)
        {
            var session = new Session(root);
            try
            {
                session._lifetime.Args = ["--data-directory", root.DirectoryPath];
                var app = new App { ApplicationLifetime = session._lifetime };
                app.OnFrameworkInitializationCompleted();
                session.Window.Width = width;
                session.Window.Height = 800;
                session.Window.Show();
                var model = Assert.IsType<MainWindowViewModel>(session.Window.DataContext);
                await UntilAsync(() => model.Status == "Pronto · armazenamento local");
                session.Window.UpdateLayout();
                return session;
            }
            catch
            {
                session.Dispose();
                throw;
            }
        }

        public async Task<Window> OpenAppearanceAsync()
        {
            Click(Find<Button>(Window, "OpenAppearanceButton"));
            await UntilAsync(() => Window.OwnedWindows.Any(child => child.IsVisible && child.Title == "Aparência"));
            var dialog = Assert.Single(Window.OwnedWindows, child => child.IsVisible && child.Title == "Aparência");
            dialog.UpdateLayout();
            return dialog;
        }

        public void Dispose()
        {
            if (_lifetime.MainWindow is { } window)
            {
                window.DataContext = null;
                foreach (var child in window.OwnedWindows.ToArray()) child.Close();
                window.Close();
            }
            _lifetime.Dispose();
            Dispatcher.UIThread.RunJobs();
        }
    }
}
