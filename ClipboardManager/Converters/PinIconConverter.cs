using System.Globalization;
using System.Windows.Data;

namespace ClipboardManager.Converters;

public class PinIconConverter : IValueConverter
{
    private const string PinnedGlyph = "\uE840";
    private const string UnpinnedGlyph = "\uE718";

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isPinned = value is bool b && b;
        return isPinned ? PinnedGlyph : UnpinnedGlyph;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
