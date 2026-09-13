using System.Globalization;
using Yazero_Finance.Models;

namespace Yazero_Finance.Converters;

public class DashboardTimeRangeConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not DashboardTimeRange timeRange)
            return string.Empty;

        return timeRange switch
        {
            DashboardTimeRange.OneWeek => "1 Woche",
            DashboardTimeRange.OneMonth => "1 Monat",
            DashboardTimeRange.ThreeMonths => "3 Monate",
            DashboardTimeRange.TwelveMonths => "12 Monate",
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