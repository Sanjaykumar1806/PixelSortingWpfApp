using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PixelSorter.App.Converters;

/// <summary>
/// Converts bool to Visibility. Supports inversion via ConverterParameter="Invert".
/// </summary>
[ValueConversion(typeof(bool), typeof(Visibility))]
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool boolValue = value is true;
        bool invert = parameter is string s && s == "Invert";
        bool show = invert ? !boolValue : boolValue;
        return show ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
