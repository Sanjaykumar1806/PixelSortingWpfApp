using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PixelSorter.App.Converters;

/// <summary>
/// Converts a boolean (HasSorted) to a descriptive sort-state string for the UI.
/// </summary>
[ValueConversion(typeof(bool), typeof(string))]
public class SortStateToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is true ? "Sorted by Hue ✓" : "Unsorted";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
