using SQLite;

namespace Yazero_Finance.Models;

public class Transaction
{
    [PrimaryKey]
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    public string Title { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    public string? Category { get; set; }

    public string? Note { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsAppliedToAccount { get; set; }

    [Ignore]
    public string AccountName { get; set; } = string.Empty;

    [Ignore]
    public string DisplayAmount =>
        Type == TransactionType.Income
            ? $"+{Amount:N2} €"
            : $"-{Amount:N2} €";

    [Ignore]
    public string DaysUntilDisplay
    {
        get
        {
            var days = (Date.Date - DateTime.Today).Days;

            return days switch
            {
                0 => "Heute",
                1 => "Morgen",
                _ => $"In {days} Tagen"
            };
        }
    }
}