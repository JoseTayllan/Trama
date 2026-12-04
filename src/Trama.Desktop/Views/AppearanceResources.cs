using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Trama.Application.Storage;

namespace Trama.Desktop.Views;

internal static class AppearanceResources
{
    public static AppearancePalette ReadDefaults(StyledElement root)
    {
        string Read(string name) => root.TryFindResource($"TramaColor{name}", out var resource) && resource is Color color
            ? $"#{color.R:X2}{color.G:X2}{color.B:X2}"
            : throw new InvalidOperationException($"Missing Trama color resource: {name}.");

        return new AppearancePalette(Read("Window"), Read("Surface"), Read("Text"), Read("Accent"))
        {
            Advanced = new AppearanceAdvancedColors
            {
                Sidebar = Read("Sidebar"),
                Input = Read("Input"),
                Border = Read("Border"),
                SecondaryText = Read("Muted"),
                NotebookPaper = Read("NotebookPaper"),
                NotebookMargin = Read("NotebookMargin"),
                Success = Read("Positive"),
                Error = Read("Error")
            }
        };
    }

    public static void Update(StyledElement root, ref ResourceDictionary? current, AppearancePalette palette, AppearancePalette defaults)
    {
        var next = new ResourceDictionary();

        void Override(string name, string? value, string? defaultValue, params string[] aliases)
        {
            if (value is null || string.Equals(value, defaultValue, StringComparison.OrdinalIgnoreCase)) return;
            SetColor(next, name, Color.Parse(value), aliases);
        }

        Override("Window", palette.Background, defaults.Background);
        Override("Surface", palette.Surface, defaults.Surface);
        Override("Text", palette.Text, defaults.Text);
        Override("Accent", palette.Accent, defaults.Accent, "TramaAgendaStudyBrush", "TramaProseForegroundTealBrush");
        Override("Sidebar", palette.Advanced?.Sidebar, defaults.Advanced?.Sidebar);
        Override("Input", palette.Advanced?.Input, defaults.Advanced?.Input);
        Override("Border", palette.Advanced?.Border, defaults.Advanced?.Border);
        Override("Muted", palette.Advanced?.SecondaryText, defaults.Advanced?.SecondaryText);
        Override("NotebookPaper", palette.Advanced?.NotebookPaper, defaults.Advanced?.NotebookPaper);
        Override("NotebookMargin", palette.Advanced?.NotebookMargin, defaults.Advanced?.NotebookMargin);
        Override("Positive", palette.Advanced?.Success, defaults.Advanced?.Success);
        Override("Error", palette.Advanced?.Error, defaults.Advanced?.Error, "TramaProseForegroundCoralBrush");

        if (next.TryGetValue("TramaColorAccent", out var accentValue) && accentValue is Color accent)
        {
            var background = Color.Parse(palette.Background);
            var label = Luminance(accent) > 0.179 ? Colors.Black : Colors.White;
            SetColor(next, "OnAccent", label);
            SetColor(next, "AccentHover", Blend(accent, label == Colors.Black ? Colors.White : Colors.Black, 0.12));
            SetColor(next, "AccentPressed", Blend(accent, label == Colors.Black ? Colors.Black : Colors.White, 0.12));
            SetColor(next, "AccentSoft", Blend(background, accent, 0.22));
        }

        var dictionaries = root.Resources.MergedDictionaries;
        if (next.Count == 0)
        {
            if (current is not null) dictionaries.Remove(current);
            current = null;
            return;
        }

        var index = current is null ? -1 : dictionaries.IndexOf(current);
        if (index >= 0) dictionaries[index] = next;
        else dictionaries.Add(next);
        current = next;
    }

    private static void SetColor(ResourceDictionary resources, string name, Color color, params string[] aliases)
    {
        resources[$"TramaColor{name}"] = color;
        var brush = new SolidColorBrush(color);
        resources[$"Trama{name}Brush"] = brush;
        foreach (var alias in aliases) resources[alias] = brush;
    }

    private static Color Blend(Color first, Color second, double weight)
    {
        byte Mix(byte left, byte right) => (byte)Math.Round(left + (right - left) * weight);
        return Color.FromRgb(Mix(first.R, second.R), Mix(first.G, second.G), Mix(first.B, second.B));
    }

    private static double Luminance(Color color)
    {
        double Linear(byte channel)
        {
            var value = channel / 255d;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);
    }
}
