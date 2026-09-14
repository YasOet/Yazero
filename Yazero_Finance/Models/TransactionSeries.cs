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
}