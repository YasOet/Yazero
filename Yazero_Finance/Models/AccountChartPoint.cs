namespace Yazero_Finance.Models;

public class AccountChartPoint
{
    public DateTime Date { get; set; }

    public Guid AccountId { get; set; }

    public string AccountName { get; set; } = string.Empty;

    public decimal Capital { get; set; }

    public decimal Belastung { get; set; }

    public decimal Einnahme { get; set; }

    public bool IsProjected { get; set; }
}