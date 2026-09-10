using System.Globalization;
using Yazero_Finance.Models;

namespace Yazero_Finance.Converters;

public class TransactionTypeConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not TransactionType transactionType)
            return string.Empty;

        return transactionType switch
        {
            TransactionType.Income => "Einnahme",
            TransactionType.Expense => "Ausgabe",
            _ => "Unbekannt"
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