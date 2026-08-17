using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ClipboardManager.Converters;

/// <summary>
/// Returns Visible when the bound count is 0, Collapsed otherwise.
/// Used to show an "empty state" panel behind/instead of the list.
/// </summary>
public class CountToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int count)
        {
            return count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        return Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
