using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ClipboardManager.Converters;

/// <summary>
/// Returns Visible when the bound string is null/empty, Collapsed otherwise.
/// Used to fake a placeholder/watermark on the search TextBox.
/// </summary>
public class StringEmptyToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var text = value as string;
        var isEmpty = string.IsNullOrEmpty(text);

        var invert = string.Equals(parameter as string, "Invert", StringComparison.OrdinalIgnoreCase);
        if (invert)
        {
            isEmpty = !isEmpty;
        }

        return isEmpty ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
