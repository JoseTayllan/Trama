using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Trama.Application.Storage;
using Trama.Desktop.ViewModels;

namespace Trama.Desktop.Views;

public sealed partial class AppearanceDialog : Window
{
    private sealed record ColorField(string Id, Func<AppearancePalette, string?> Read,
        Func<AppearancePalette, string, AppearancePalette> Write);

    private static readonly ColorField[] Fields =
    [
        new("Background", p => p.Background, (p, text) => p with { Background = text }),
        new("Surface", p => p.Surface, (p, text) => p with { Surface = text }),
        new("Text", p => p.Text, (p, text) => p with { Text = text }),
        new("Accent", p => p.Accent, (p, text) => p with { Accent = text }),
        Advanced("Sidebar", a => a.Sidebar, (a, color) => a with { Sidebar = color }),
        Advanced("Input", a => a.Input, (a, color) => a with { Input = color }),
        Advanced("Border", a => a.Border, (a, color) => a with { Border = color }),
        Advanced("SecondaryText", a => a.SecondaryText, (a, color) => a with { SecondaryText = color }),
        Advanced("NotebookPaper", a => a.NotebookPaper, (a, color) => a with { NotebookPaper = color }),
        Advanced("NotebookMargin", a => a.NotebookMargin, (a, color) => a with { NotebookMargin = color }),
        Advanced("Success", a => a.Success, (a, color) => a with { Success = color }),
        Advanced("Error", a => a.Error, (a, color) => a with { Error = color })
    ];

    private readonly AppearancePalette? _defaults;
    private AppearanceEditorViewModel? Editor => DataContext as AppearanceEditorViewModel;
    private ResourceDictionary? _previewResources;
    private bool _updatingFields;

    public AppearanceDialog() => InitializeComponent();

    internal AppearanceDialog(AppearanceEditorViewModel editor, AppearancePalette defaults) : this()
    {
        _defaults = defaults;
        Resources["SystemAccentColor"] = Color.Parse(defaults.Accent);
        DataContext = editor;
        RefreshFields();
        RefreshPreview();
        AppearanceTabs.SelectionChanged += (_, _) => ResizeForSelectedTab();
        editor.PropertyChanged += EditorChanged;
        Closed += (_, _) => editor.PropertyChanged -= EditorChanged;
    }

    private static ColorField Advanced(string id, Func<AppearanceAdvancedColors, string?> read,
        Func<AppearanceAdvancedColors, string?, AppearanceAdvancedColors> write) =>
        new(id, palette => palette.Advanced is { } colors ? read(colors) : null,
            (palette, text) => palette with
            {
                Advanced = write(palette.Advanced ?? new AppearanceAdvancedColors(),
                    string.IsNullOrEmpty(text) ? null : text)
            });

    private void ResizeForSelectedTab() =>
        Height = Math.Min(MaxHeight, AppearanceTabs.SelectedIndex == 1 ? 625 : 510);

    private void RefreshFields()
    {
        if (Editor is not { } editor) return;
        _updatingFields = true;
        try
        {
            foreach (var field in Fields)
                this.FindControl<TextBox>($"Appearance{field.Id}Input")!.Text = field.Read(editor.Preview);
        }
        finally
        {
            _updatingFields = false;
        }
    }

    private void RefreshPreview()
    {
        if (Editor is not { } editor || _defaults is not { } defaults) return;
        var palette = editor.Preview;
        AppearanceResources.Update(AppearancePreview, ref _previewResources, palette, defaults);
        foreach (var field in Fields)
        {
            if (Color.TryParse(field.Read(palette), out var color))
                this.FindControl<Border>($"Appearance{field.Id}Swatch")!.Background = new SolidColorBrush(color);
        }
    }

    private void EditorChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppearanceEditorViewModel.Preview)) RefreshPreview();
    }

    private void ColorChanged(object? sender, TextChangingEventArgs e)
    {
        if (_updatingFields || Editor is not { } editor || sender is not TextBox { Tag: string id } input) return;
        var field = Fields.Single(option => option.Id == id);
        editor.Draft = field.Write(editor.Draft, input.Text ?? string.Empty);
    }

    private void RestoreClicked(object? sender, RoutedEventArgs e)
    {
        Editor?.RestoreDefaults();
        RefreshFields();
    }

    private void CancelClicked(object? sender, RoutedEventArgs e)
    {
        if (Editor is { IsBusy: true }) return;
        Editor?.Cancel();
        Close();
    }

    private async void ApplyClicked(object? sender, RoutedEventArgs e)
    {
        if (Editor is { } editor && await editor.ApplyAsync()) Close(editor.Preview);
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (Editor is { IsBusy: true }) e.Cancel = true;
        base.OnClosing(e);
    }
}
