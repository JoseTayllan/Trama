using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using Trama.Application.Knowledge;
using Trama.Desktop;
using Trama.Desktop.ViewModels;
using Trama.Desktop.Views;

namespace Trama.IntegrationTests.Knowledge;

public sealed class LibraryOverviewUiTests
{
    [AvaloniaFact]
    public async Task Landing_ShowsRealDataAndKeepsTheEditorOutOfTheOverview()
    {
        using var f = await Fixture.OpenAsync();
        var overview = f.Control<ScrollViewer>("LibraryOverviewScroll");
        Assert.True(overview.IsEffectivelyVisible);
        await f.UntilAsync(() => f.Labels(overview).Contains("Fundamentos de C#"));

        var labels = f.Labels(overview);
        Assert.Contains("Visão geral do acervo", labels);
        Assert.Contains("Espaços", labels);
        Assert.Contains("Cadernos", labels);
        Assert.Contains("Páginas", labels);
        Assert.Contains("Não organizadas", labels);
        Assert.Contains("Estudos de software", labels);
        Assert.Contains("csharp", labels);
        Assert.False(f.Control<NotebookEditorView>("CurrentPageEditor").IsEffectivelyVisible);
        Assert.False(f.Control<Button>("HeaderSavePageButton").IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public async Task RecentPage_OpensTheEditorAndHidesTheOverview()
    {
        using var f = await Fixture.OpenAsync();
        var row = await f.ButtonAsync("LibraryOverviewRecentPageButton", "Fundamentos de C#");
        row.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await f.UntilAsync(() => f.Library.SelectedPage?.Title == "Fundamentos de C#");

        Assert.True(f.Control<NotebookEditorView>("CurrentPageEditor").IsEffectivelyVisible);
        Assert.False(f.Control<ScrollViewer>("LibraryOverviewScroll").IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public async Task SpaceRow_SelectsItsSpaceAndShowsItsNotebookInTheSidebar()
    {
        using var f = await Fixture.OpenAsync();
        var row = await f.ButtonAsync("LibraryOverviewSpaceButton");
        row.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await f.UntilAsync(() => f.Library.SelectedSpace?.Title == "Estudos de software");

        Assert.Equal("Programação", Assert.Single(f.Library.Notebooks).Title);
        Assert.Same(f.Library.SelectedSpace, f.Control<ListBox>("SpaceList").SelectedItem);
    }

    [AvaloniaFact]
    public async Task Tag_OpensExactSearchAndShowsTheMatchingPage()
    {
        using var f = await Fixture.OpenAsync();
        var row = await f.ButtonAsync("LibraryOverviewTagButton");
        row.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await f.UntilAsync(() => f.Library.IsSearchOpen);

        Assert.Equal("csharp", f.Library.SearchTag);
        Assert.Equal("Fundamentos de C#", Assert.Single(f.Library.SearchResults).Title);
        Assert.True(f.Control<ListBox>("SearchResultList").IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public async Task UnfiledShortcut_StillAllowsOpeningAPageWithoutANotebook()
    {
        using var f = await Fixture.OpenAsync();
        var button = f.Control<Button>("LibraryOverviewUnfiledButton");
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await f.UntilAsync(() => f.Control<ListBox>("PageList").IsEffectivelyVisible &&
            f.Library.Pages.Any(page => page.Title == "Ideia sem caderno"));

        var list = f.Control<ListBox>("PageList");
        list.SelectedItem = Assert.Single(f.Library.Pages, page => page.Title == "Ideia sem caderno");
        await f.UntilAsync(() => f.Library.SelectedPage?.Title == "Ideia sem caderno");
        Assert.True(f.Control<NotebookEditorView>("CurrentPageEditor").IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public async Task EmptyLibrary_ExplainsTheEmptySectionsAndKeepsRefreshAvailable()
    {
        using var f = await Fixture.OpenAsync(seed: false);
        var overview = f.Control<ScrollViewer>("LibraryOverviewScroll");
        await f.UntilAsync(() => f.Labels(overview).Contains("Nenhum espaço cadastrado."));

        var labels = f.Labels(overview);
        Assert.Contains("Nenhuma edição recente.", labels);
        Assert.Contains("Nenhuma tag em uso.", labels);
        Assert.True(f.Control<Button>("LibraryOverviewRefreshButton").IsEffectivelyEnabled);
    }

    [AvaloniaFact]
    public async Task RefreshButton_ReplacesDisplayedDataAfterAnEdit()
    {
        using var f = await Fixture.OpenAsync(seed: false);
        var overview = f.Control<ScrollViewer>("LibraryOverviewScroll");
        await f.UntilAsync(() => f.Labels(overview).Contains("Nenhuma edição recente."));
        await SaveAsync(f.Services.GetRequiredService<ILibraryActions>(), "Nova edição");
        f.Control<Button>("LibraryOverviewRefreshButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        await f.UntilAsync(() => f.Labels(overview).Contains("Nova edição"));
    }

    [AvaloniaTheory]
    [InlineData(760)]
    [InlineData(1440)]
    public async Task WindowWidths_KeepOverviewWithinItsViewport(int width)
    {
        using var f = await Fixture.OpenAsync(width);
        var overview = f.Control<ScrollViewer>("LibraryOverviewScroll");
        await f.UntilAsync(() => f.Labels(overview).Contains("Fundamentos de C#"));

        Assert.True(overview.Viewport.Width > 0);
        Assert.True(overview.Extent.Width <= overview.Viewport.Width + 1);
        Assert.True(f.Control<Button>("LibraryOverviewUnfiledButton").IsEffectivelyVisible);
    }

    private static async Task<NotebookSnapshot> SaveAsync(ILibraryActions actions, string title, Guid? notebookId = null)
    {
        var page = new NotebookSnapshot(Guid.NewGuid(), title, [new NotebookTextBlock(Guid.NewGuid(), "Exemplo")]);
        Assert.Equal(NotebookSaveStatus.Saved, (await actions.SaveInNotebookAsync(page, notebookId)).Status);
        return page;
    }

    private sealed class Fixture(NotebookTestWorkspace root, ServiceProvider services,
        LibraryViewModel library, LibraryWorkspaceView view, Window window) : IDisposable
    {
        public LibraryViewModel Library { get; } = library;
        public ServiceProvider Services { get; } = services;

        public static async Task<Fixture> OpenAsync(int width = 1440, bool seed = true)
        {
            var root = new NotebookTestWorkspace();
            ServiceProvider? services = null;
            try
            {
                services = await DesktopComposition.CreateAsync(root.DirectoryPath);
                if (seed)
                {
                    var actions = services.GetRequiredService<ILibraryActions>();
                    var space = await actions.CreateSpaceAsync("Estudos de software");
                    var notebook = await actions.CreateNotebookAsync(space.Id, "Programação");
                    var page = await SaveAsync(actions, "Fundamentos de C#", notebook.Id);
                    await SaveAsync(actions, "Ideia sem caderno");
                    await services.GetRequiredService<IKnowledgeDiscovery>().SetPageTagsAsync(page.Id, ["csharp"]);
                }

                var library = services.GetRequiredService<LibraryViewModel>();
                await library.InitializeAsync();
                var view = new LibraryWorkspaceView(library) { UseModuleShell = true };
                var window = new Window { Width = width, Height = 810, Content = view };
                window.Show();
                window.UpdateLayout();
                return new Fixture(root, services, library, view, window);
            }
            catch
            {
                services?.Dispose();
                root.Dispose();
                throw;
            }
        }

        public T Control<T>(string name) where T : Control => Assert.IsAssignableFrom<T>(view.FindControl<T>(name));

        public async Task<Button> ButtonAsync(string name, string? title = null)
        {
            Control<ScrollViewer>("LibraryOverviewScroll");
            IEnumerable<Button> MatchingButtons() => VisibleButtons(name).Where(button =>
                title is null || Labels(button).Contains(title));

            await UntilAsync(() => MatchingButtons().Any());
            return MatchingButtons().First();
        }

        private IEnumerable<Button> VisibleButtons(string name) =>
            view.GetVisualDescendants().OfType<Button>().Where(button => button.Name == name && button.IsEffectivelyVisible);

        public string?[] Labels(Control container) => container.GetVisualDescendants().OfType<TextBlock>()
            .Where(label => label.IsEffectivelyVisible).Select(label => label.Text).ToArray();

        public async Task UntilAsync(Func<bool> ready)
        {
            var timeout = Stopwatch.StartNew();
            while (true)
            {
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                if (ready()) return;
                Assert.True(timeout.Elapsed < TimeSpan.FromSeconds(5), "A interface do acervo não chegou ao estado esperado.");
                await Task.Delay(10);
            }
        }

        public void Dispose()
        {
            window.Close();
            Services.Dispose();
            root.Dispose();
        }
    }
}
