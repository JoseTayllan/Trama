using Microsoft.Extensions.DependencyInjection;
using Trama.Application.Knowledge;
using Trama.Desktop;
using Trama.Desktop.ViewModels;
using Trama.Infrastructure.Persistence;

namespace Trama.IntegrationTests.Knowledge;

public sealed class LibraryOverviewNavigationTests
{
    [Fact]
    public async Task Refresh_LoadsCountsAndRecentPagesFromTheSameProfile()
    {
        using var fixture = await Fixture.CreateAsync();
        var page = await fixture.SaveAsync("Pesquisa");
        var other = await fixture.SaveAsync("Roteiro");

        Assert.True(await RefreshAsync(fixture.Library));

        Assert.Equal(2, Assert.IsType<LibraryOverview>(Property(fixture.Library, "Overview")).PageCount);
        Assert.Equal(new[] { page.Id, other.Id }.Order(), RecentIds(fixture.Library).Order());
    }

    [Fact]
    public async Task EmptyProfile_IsAValidResult()
    {
        using var fixture = await Fixture.CreateAsync();

        Assert.True(await RefreshAsync(fixture.Library));

        Assert.Equal(0, Assert.IsType<LibraryOverview>(Property(fixture.Library, "Overview")).PageCount);
        Assert.Empty(RecentIds(fixture.Library));
        Assert.Equal(false, Property(fixture.Library, "HasOverviewError"));
    }

    [Fact]
    public async Task FailedRefresh_ReportsFailureAndKeepsTheEditor()
    {
        using var fixture = await Fixture.CreateAsync();
        var absentDatabase = Path.Combine(fixture.Root.DirectoryPath, "missing.db");
        using var library = new LibraryViewModel(fixture.Actions, fixture.Prompt,
            discovery: new SqliteKnowledgeDiscovery(absentDatabase));
        var editor = library.Editor;
        editor.Title = "Rascunho";

        Assert.False(await RefreshAsync(library));

        Assert.Equal(true, Property(library, "HasOverviewError"));
        Assert.Null(Property(library, "Overview"));
        Assert.Same(editor, library.Editor);
        Assert.True(editor.HasUnsavedChanges);
        Assert.False(File.Exists(absentDatabase));
    }

    [Fact]
    public async Task Refresh_UpdatesSavedDataWithoutResolvingTheDraft()
    {
        using var fixture = await Fixture.CreateAsync();
        var editor = fixture.Library.Editor;
        editor.Title = "Rascunho";
        Assert.True(await RefreshAsync(fixture.Library));
        var page = await fixture.SaveAsync("Página salva");

        Assert.True(await RefreshAsync(fixture.Library));

        Assert.Equal(1, Assert.IsType<LibraryOverview>(Property(fixture.Library, "Overview")).PageCount);
        Assert.Equal(page.Id, Assert.Single(RecentIds(fixture.Library)));
        Assert.Same(editor, fixture.Library.Editor);
        Assert.Equal("Rascunho", editor.Title);
        Assert.True(editor.HasUnsavedChanges);
        Assert.Equal(0, fixture.Prompt.Calls);
    }

    [Fact]
    public async Task SpaceAction_SelectsTheSpaceByIdentity()
    {
        using var fixture = await Fixture.CreateAsync();
        await fixture.Actions.CreateSpaceAsync("Estudos");
        var target = await fixture.Actions.CreateSpaceAsync("Estudos");
        var notebook = await fixture.Actions.CreateNotebookAsync(target.Id, "Física");
        await fixture.Library.InitializeAsync();
        Assert.True(await RefreshAsync(fixture.Library));

        Assert.True(await ActionAsync(fixture.Library, "OpenOverviewSpaceAsync", target.Id));

        Assert.Equal(target.Id, fixture.Library.SelectedSpaceId);
        Assert.Equal(notebook.Id, Assert.Single(fixture.Library.Notebooks).Id);
    }

    [Fact]
    public async Task RecentPageAction_ResolvesTheLocationAfterAMove()
    {
        using var fixture = await Fixture.CreateAsync();
        var oldSpace = await fixture.Actions.CreateSpaceAsync("Estudos");
        var oldNotebook = await fixture.Actions.CreateNotebookAsync(oldSpace.Id, "Rascunhos");
        var destination = await fixture.Actions.CreateSpaceAsync("Projetos");
        var destinationNotebook = await fixture.Actions.CreateNotebookAsync(destination.Id, "Referências");
        var page = await fixture.SaveAsync("Pesquisa", oldNotebook.Id);
        Assert.True(await RefreshAsync(fixture.Library));
        await fixture.Services.GetRequiredService<ILibraryManagementActions>().MovePageAsync(page.Id, destinationNotebook.Id);

        Assert.True(await ActionAsync(fixture.Library, "OpenOverviewPageAsync", page.Id));

        Assert.Equal(page.Id, fixture.Library.Editor.PageId);
        Assert.Equal(destination.Id, fixture.Library.SelectedSpaceId);
        Assert.Equal(destinationNotebook.Id, fixture.Library.SelectedNotebookId);
    }

    [Fact]
    public async Task RecentPageAction_CancellingKeepsTheDraftAndSelection()
    {
        using var fixture = await Fixture.CreateAsync();
        var current = await fixture.SaveAsync("Em edição");
        var other = await fixture.SaveAsync("Outra página");
        await fixture.Library.InitializeAsync();
        Assert.True(await fixture.Library.OpenPageAsync(current.Id));
        Assert.True(await RefreshAsync(fixture.Library));
        var editor = fixture.Library.Editor;
        editor.Title = "Alteração pendente";

        Assert.False(await ActionAsync(fixture.Library, "OpenOverviewPageAsync", other.Id));

        Assert.Equal(1, fixture.Prompt.Calls);
        Assert.Same(editor, fixture.Library.Editor);
        Assert.Equal(current.Id, editor.PageId);
        Assert.Equal("Alteração pendente", editor.Title);
        Assert.True(editor.HasUnsavedChanges);
    }

    [Fact]
    public async Task RecentPageAction_OnTheOpenPageKeepsTheEditorWithoutPrompting()
    {
        using var fixture = await Fixture.CreateAsync();
        var page = await fixture.SaveAsync("Em edição");
        await fixture.Library.InitializeAsync();
        Assert.True(await fixture.Library.OpenPageAsync(page.Id));
        Assert.True(await RefreshAsync(fixture.Library));
        var editor = fixture.Library.Editor;
        editor.Title = "Alteração pendente";

        Assert.True(await ActionAsync(fixture.Library, "OpenOverviewPageAsync", page.Id));

        Assert.Same(editor, fixture.Library.Editor);
        Assert.True(editor.HasUnsavedChanges);
        Assert.Equal(0, fixture.Prompt.Calls);
    }

    [Fact]
    public async Task TagAction_UsesExactSearchWithoutReplacingTheDraft()
    {
        using var fixture = await Fixture.CreateAsync();
        var match = await fixture.SaveAsync("Referência");
        var other = await fixture.SaveAsync("Também sobre csharp");
        var discovery = fixture.Services.GetRequiredService<IKnowledgeDiscovery>();
        await discovery.SetPageTagsAsync(match.Id, ["csharp"]);
        await discovery.SetPageTagsAsync(other.Id, ["csharp avançado"]);
        Assert.True(await RefreshAsync(fixture.Library));
        var editor = fixture.Library.Editor;
        editor.Title = "Rascunho";
        fixture.Library.SearchQuery = "busca antiga";

        Assert.True(await ActionAsync(fixture.Library, "SearchOverviewTagAsync", "CSHARP"));

        Assert.True(fixture.Library.IsSearchOpen);
        Assert.Equal(string.Empty, fixture.Library.SearchQuery);
        Assert.Equal("csharp", fixture.Library.SearchTag);
        Assert.Equal(match.Id, Assert.Single(fixture.Library.SearchResults).PageId);
        Assert.Same(editor, fixture.Library.Editor);
        Assert.True(editor.HasUnsavedChanges);
        Assert.Equal(0, fixture.Prompt.Calls);
    }

    // Discover the proposed entry points so the RED suite compiles before they exist.
    private static Task<bool> ActionAsync(LibraryViewModel library, string name, params object[] args)
    {
        var method = typeof(LibraryViewModel).GetMethod(name, args.Select(arg => arg.GetType()).ToArray());
        Assert.NotNull(method);
        return Assert.IsAssignableFrom<Task<bool>>(method.Invoke(library, args));
    }

    private static Task<bool> RefreshAsync(LibraryViewModel library) => ActionAsync(library, "RefreshOverviewAsync");

    private static object? Property(LibraryViewModel library, string name)
    {
        var property = typeof(LibraryViewModel).GetProperty(name);
        Assert.NotNull(property);
        return property.GetValue(library);
    }

    private static IEnumerable<Guid> RecentIds(LibraryViewModel library) =>
        Assert.IsAssignableFrom<IReadOnlyList<RecentPage>>(Property(library, "OverviewRecentPages"))
            .Select(recent => recent.Page.PageId);

    private sealed class CancelPrompt : IUnsavedChangesPrompt
    {
        public int Calls { get; private set; }

        public Task<UnsavedChangesChoice> ChooseAsync()
        {
            Calls++;
            return Task.FromResult(UnsavedChangesChoice.Cancel);
        }
    }

    private sealed class Fixture(NotebookTestWorkspace root, ServiceProvider services, CancelPrompt prompt) : IDisposable
    {
        public NotebookTestWorkspace Root { get; } = root;
        public ServiceProvider Services { get; } = services;
        public CancelPrompt Prompt { get; } = prompt;
        public LibraryViewModel Library { get; } = services.GetRequiredService<LibraryViewModel>();
        public ILibraryActions Actions => Services.GetRequiredService<ILibraryActions>();

        public static async Task<Fixture> CreateAsync()
        {
            var root = new NotebookTestWorkspace();
            var prompt = new CancelPrompt();
            try
            {
                var services = await DesktopComposition.CreateAsync(root.DirectoryPath, unsavedChangesPrompt: prompt);
                return new Fixture(root, services, prompt);
            }
            catch
            {
                root.Dispose();
                throw;
            }
        }

        public async Task<NotebookSnapshot> SaveAsync(string title, Guid? notebookId = null)
        {
            var page = new NotebookSnapshot(Guid.NewGuid(), title, [new NotebookTextBlock(Guid.NewGuid(), "Texto fictício")]);
            Assert.Equal(NotebookSaveStatus.Saved, (await Actions.SaveInNotebookAsync(page, notebookId)).Status);
            return page;
        }

        public void Dispose()
        {
            Services.Dispose();
            Root.Dispose();
        }
    }
}
