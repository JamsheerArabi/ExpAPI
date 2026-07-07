namespace ExpenseTracker.Api.Models;

public class ExpenseSummary
{
    public decimal Total { get; set; }
    public int Count { get; set; }
    public Dictionary<string, decimal> ByCategory { get; set; } = new();
}
