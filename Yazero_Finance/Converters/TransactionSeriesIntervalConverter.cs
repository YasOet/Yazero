using System.Globalization;

namespace Yazero_Finance.Converters;

public class TransactionSeriesIntervalConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        return value switch
        {
            Models.TransactionSeriesInterval.Weekly => "Wöchentlich",
            Models.TransactionSeriesInterval.Monthly => "Monatlich",
            Models.TransactionSeriesInterval.Yearly => "Jährlich",
            _ => string.Empty
        };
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