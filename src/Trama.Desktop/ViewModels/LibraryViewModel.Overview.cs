using Trama.Application.Knowledge;

namespace Trama.Desktop.ViewModels;

public sealed partial class LibraryViewModel
{
    private sealed record OverviewSnapshot(LibraryOverview Summary, IReadOnlyList<RecentPage> RecentPages);

    private OverviewSnapshot? _overviewSnapshot;
    private bool _isOverviewLoading;
    private bool _hasOverviewError;
    private bool _overviewSelected = true;

    public bool HasOverviewAccess => _discovery is ILibraryOverviewReader;
    public bool IsOverviewVisible => HasOverviewAccess && _overviewSelected;
    public bool CanReturnToOverview => HasOverviewAccess && !IsOverviewVisible;
    public bool IsPageEditorVisible => CanShowEditor && !IsOverviewVisible;
    public bool HasOverviewSnapshot => _overviewSnapshot is not null;
    public bool HasNoOverviewSpaces => HasOverviewSnapshot && Overview!.Spaces.Count == 0;
    public bool HasNoOverviewTags => HasOverviewSnapshot && Overview!.TopTags.Count == 0;
    public bool HasNoOverviewRecentPages => HasOverviewSnapshot && OverviewRecentPages.Count == 0;

    private void SetOverviewSelected(bool selected)
    {
        if (_overviewSelected == selected) return;
        _overviewSelected = selected;
        OnPropertyChanged(nameof(IsOverviewVisible));
        OnPropertyChanged(nameof(CanReturnToOverview));
        OnPropertyChanged(nameof(IsPageEditorVisible));
    }

    public LibraryOverview? Overview => _overviewSnapshot?.Summary;
    public IReadOnlyList<RecentPage> OverviewRecentPages => _overviewSnapshot?.RecentPages ?? [];
    public bool IsOverviewLoading
    {
        get => _isOverviewLoading;
        private set => SetProperty(ref _isOverviewLoading, value);
    }

    public bool HasOverviewError
    {
        get => _hasOverviewError;
        private set => SetProperty(ref _hasOverviewError, value);
    }

    public Task<bool> RefreshOverviewAsync() => NavigateAsync(async () =>
    {
        IsOverviewLoading = true;
        HasOverviewError = false;
        try
        {
            if (_discovery is not ILibraryOverviewReader reader)
            {
                HasOverviewError = true;
                return false;
            }

            var summary = await reader.ReadOverviewAsync();
            var recentPages = await ReadRecentPagesAsync();
            _overviewSnapshot = new OverviewSnapshot(summary, recentPages);
            OnPropertyChanged(nameof(Overview));
            OnPropertyChanged(nameof(OverviewRecentPages));
            OnPropertyChanged(nameof(HasOverviewSnapshot));
            OnPropertyChanged(nameof(HasNoOverviewSpaces));
            OnPropertyChanged(nameof(HasNoOverviewTags));
            OnPropertyChanged(nameof(HasNoOverviewRecentPages));
            return true;
        }
        catch (Exception)
        {
            HasOverviewError = true;
            return false;
        }
        finally
        {
            IsOverviewLoading = false;
        }
    }, resolveChanges: false);

    public Task<bool> OpenOverviewSpaceAsync(Guid spaceId) => SelectSpaceAsync(spaceId, refreshSpaces: true);

    public Task<bool> OpenOverviewPageAsync(Guid pageId) => pageId == Editor.PageId
        ? Task.FromResult(true)
        : OpenRecentPageAsync(pageId);

    public async Task<bool> SearchOverviewTagAsync(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return false;
        var normalized = PageTags.Normalize(tag);
        if (!await SearchAsync(string.Empty, normalized)) return false;

        SearchQuery = string.Empty;
        SearchTag = normalized;
        return true;
    }
}
