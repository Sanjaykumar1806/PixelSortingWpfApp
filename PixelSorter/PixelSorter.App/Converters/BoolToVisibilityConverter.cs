using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PixelSorter.App.Converters;

/// <summary>Converts bool to Visibility. Use ConverterParameter="Invert" to reverse.</summary>
[ValueConversion(typeof(bool), typeof(Visibility))]
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool show = value is true;
        if (parameter is string s && s == "Invert") show = !show;
        return show ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
