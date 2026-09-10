using System.Globalization;
using Yazero_Finance.Models;

namespace Yazero_Finance.Converters;

public class TransactionAmountColorConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not TransactionType transactionType)
            return Colors.Gray;

        return transactionType switch
        {
            TransactionType.Income => Colors.Green,
            TransactionType.Expense => Colors.Red,
            _ => Colors.Gray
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