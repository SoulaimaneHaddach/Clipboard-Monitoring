using System.Globalization;
using System.Windows.Data;

namespace ClipboardManager.Converters;

/// <summary>
/// Returns a filled pin glyph when IsPinned is true, an outline pin glyph otherwise.
/// Glyphs are from the "Segoe MDL2 Assets" font that ships with Windows.
/// </summary>
public class PinIconConverter : IValueConverter
{
    private const string PinnedGlyph = "\uE840";   // PinFill
    private const string UnpinnedGlyph = "\uE718"; // Pin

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
