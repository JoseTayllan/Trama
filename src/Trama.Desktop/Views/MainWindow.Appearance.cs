using Avalonia.Controls;
using Avalonia.Interactivity;
using Trama.Application.Storage;
using Trama.Desktop.ViewModels;

namespace Trama.Desktop.Views;

public sealed partial class MainWindow
{
    private AppearancePalette? _appearanceDefaults;
    private IAppearancePreferences? _appearancePreferences;
    private ResourceDictionary? _appearanceResources;
    private bool _appearanceOpen;

    internal async Task LoadAppearanceAsync(IAppearancePreferences preferences)
    {
        _appearanceDefaults = AppearanceResources.ReadDefaults(this);
        _appearancePreferences = preferences;
        var editor = new AppearanceEditorViewModel(preferences, _appearanceDefaults);
        if (await editor.LoadAsync())
            AppearanceResources.Update(this, ref _appearanceResources, editor.Preview, _appearanceDefaults);
    }

    private async void OpenAppearanceClicked(object? sender, RoutedEventArgs e)
    {
        if (_appearanceOpen || _appearancePreferences is not { } preferences || _appearanceDefaults is not { } defaults)
            return;

        _appearanceOpen = true;
        try
        {
            var editor = new AppearanceEditorViewModel(preferences, defaults);
            await editor.LoadAsync();
            if (!IsVisible) return;
            var dialog = new AppearanceDialog(editor, defaults)
            {
                Width = Math.Min(820, Bounds.Width - 24),
                MaxHeight = Bounds.Height - 36,
                Height = Math.Min(510, Bounds.Height - 36)
            };
            if (await dialog.ShowDialog<AppearancePalette?>(this) is { } palette)
                AppearanceResources.Update(this, ref _appearanceResources, palette, defaults);
        }
        finally
        {
            _appearanceOpen = false;
        }
    }
}
