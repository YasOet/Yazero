using System.Globalization;

namespace Yazero_Finance.Converters;

public class TransactionSeriesStatusColorConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is bool isActive)
        {
            return isActive
                ? Color.FromArgb("#83C69A")
                : Color.FromArgb("#D88989");
        }

        return Color.FromArgb("#AEB6B6");
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}