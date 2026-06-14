using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ManaraApp.Converters;

public class NavActiveBgConverter : IMultiValueConverter
{
    private static readonly SolidColorBrush ActiveBrush = new(Color.FromRgb(0xE6, 0xF1, 0xFB));
    private static readonly SolidColorBrush TransparentBrush = Brushes.Transparent;

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2 && values[0] is string active && values[1] is string key)
            return string.Equals(active, key, StringComparison.OrdinalIgnoreCase) ? ActiveBrush : TransparentBrush;
        return TransparentBrush;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class NavActiveFgConverter : IMultiValueConverter
{
    private static readonly SolidColorBrush ActiveBrush = new(Color.FromRgb(0x18, 0x5F, 0xA5));
    private static readonly SolidColorBrush DefaultBrush = new(Color.FromRgb(0x6A, 0x6A, 0x62));

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2 && values[0] is string active && values[1] is string key)
            return string.Equals(active, key, StringComparison.OrdinalIgnoreCase) ? ActiveBrush : DefaultBrush;
        return DefaultBrush;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
