using SQLite;

namespace Yazero_Finance.Models;

public class TransactionSeries
{
    [PrimaryKey]
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public Guid AccountId { get; set; }

    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    public string? Category { get; set; }

    public string? Note { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public TransactionSeriesInterval Interval { get; set; }

    public DateTime? LastGeneratedDate { get; set; }

    public bool IsActive { get; set; } = true;

    [Ignore]
    public string AccountName { get; set; } = string.Empty;

    [Ignore]
    public string TypeDisplay =>
    Type == TransactionType.Income
        ? "Einnahme"
        : "Ausgabe";

    [Ignore]
    public string StatusDisplay =>
        IsActive
            ? "Aktiv"
            : "Pausiert";

    [Ignore]
    public DateTime? NextExecutionDate =>
        CalculateNextExecutionDate();

    private DateTime? CalculateNextExecutionDate()
    {
        if (!IsActive)
            return null;

        var nextDate = LastGeneratedDate is null
            ? StartDate.Date
            : Interval switch
            {
                TransactionSeriesInterval.Weekly =>
                    LastGeneratedDate.Value.Date.AddDays(7),

                TransactionSeriesInterval.Monthly =>
                    LastGeneratedDate.Value.Date.AddMonths(1),

                TransactionSeriesInterval.Yearly =>
                    LastGeneratedDate.Value.Date.AddYears(1),

                _ => StartDate.Date
            };

        if (EndDate is not null &&
            nextDate > EndDate.Value.Date)
        {
            return null;
        }

        return nextDate;
    }

    [Ignore]
    public string NextExecutionDisplay =>
        NextExecutionDate is null
            ? "Keine weitere Ausführung"
            : $"Nächste Ausführung: {NextExecutionDate.Value:dd.MM.yyyy}";
}