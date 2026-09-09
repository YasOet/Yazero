using System.Globalization;
using Yazero_Finance.Models;

namespace Yazero_Finance.Converters;

public class AccountTypeConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not AccountType accountType)
            return string.Empty;

        return accountType switch
        {
            AccountType.Checking => "Girokonto",
            AccountType.Savings => "Sparkonto",
            AccountType.CreditCard => "Kreditkarte",
            AccountType.Cash => "Bargeld",
            AccountType.Investment => "Investitionen",
            AccountType.Other => "Sonstiges",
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