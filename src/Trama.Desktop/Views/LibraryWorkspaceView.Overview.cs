using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Trama.Desktop.ViewModels;

namespace Trama.Desktop.Views;

public sealed partial class LibraryWorkspaceView
{
    private bool? _compactOverview;

    private void ConfigureOverview()
    {
        Loaded += async (_, _) => await LoadOverviewIfNeededAsync();
        DataContextChanged += async (_, _) =>
        {
            if (IsLoaded) await LoadOverviewIfNeededAsync();
        };
        LibraryOverviewScroll.SizeChanged += OverviewSizeChanged;
    }

    private async Task LoadOverviewIfNeededAsync()
    {
        if (DataContext is LibraryViewModel { IsOverviewVisible: true, HasOverviewSnapshot: false, HasOverviewError: false } library)
            await library.RefreshOverviewAsync();
    }

    private void OverviewSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (e.NewSize.Width <= 0) return;
        OverviewMetrics.Columns = e.NewSize.Width < 620 ? 2 : 4;
        OverviewArtwork.IsVisible = e.NewSize.Width >= 870;
        var compact = e.NewSize.Width < 760;
        if (_compactOverview == compact) return;

        _compactOverview = compact;
        OverviewSections.ColumnDefinitions[1].Width = new GridLength(compact ? 0 : 1, GridUnitType.Star);
        OverviewSections.ColumnSpacing = compact ? 0 : 16;
        Grid.SetColumn(OverviewSpaces, compact ? 0 : 1);
        Grid.SetRow(OverviewSpaces, compact ? 1 : 0);
        Grid.SetColumn(OverviewTags, compact ? 0 : 1);
        Grid.SetRowSpan(OverviewActivity, compact ? 1 : 2);
        Grid.SetRow(OverviewTags, compact ? 2 : 1);
    }

    private async void ShowOverviewClicked(object? sender, RoutedEventArgs e)
    {
        await ChangeSelectionAsync(async library =>
        {
            if (!await library.ShowOverviewAsync()) return false;
            await library.RefreshOverviewAsync();
            return true;
        });
    }

    private async void RefreshOverviewClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LibraryViewModel library) await library.RefreshOverviewAsync();
    }

    private async void OverviewSpaceClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Guid id }) await ChangeSelectionAsync(async library =>
        {
            if (!await library.OpenOverviewSpaceAsync(id)) return false;
            ShowSidebar(true);
            return true;
        });
    }

    private async void OverviewPageClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Guid id })
            await ChangeSelectionAsync(library => library.OpenOverviewPageAsync(id));
    }

    private async void OverviewUnfiledClicked(object? sender, RoutedEventArgs e)
    {
        await ChangeSelectionAsync(async library =>
        {
            if (!await library.ShowUnfiledAsync()) return false;
            ShowSidebar(true);
            return true;
        });
    }

    private async void OverviewTagClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tag } && DataContext is LibraryViewModel library)
            await library.SearchOverviewTagAsync(tag);
    }
}
