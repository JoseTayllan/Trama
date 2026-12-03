using System.Globalization;
using Avalonia.Data.Converters;
using Trama.Desktop.ViewModels;

namespace Trama.Desktop.Views;

internal sealed class OverviewEditAgeConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is DateTimeOffset edited ? MainWindowViewModel.FormatEditAge(edited.ToLocalTime(), DateTimeOffset.Now) : null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
