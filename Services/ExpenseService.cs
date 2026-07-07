using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public class ExpenseService : IExpenseService
{
    private readonly List<Expense> _expenses = new()
    {
        new Expense { Id = 1, Description = "Groceries", Amount = 85.50m, Category = "Food", Date = DateTime.UtcNow.AddDays(-2) },
        new Expense { Id = 2, Description = "Bus pass", Amount = 45.00m, Category = "Transport", Date = DateTime.UtcNow.AddDays(-1) },
        new Expense { Id = 3, Description = "Netflix", Amount = 15.99m, Category = "Entertainment", Date = DateTime.UtcNow }
    };

    private int _nextId = 4;

    public IEnumerable<Expense> GetAll() =>
        _expenses.OrderByDescending(e => e.Date);

    public Expense? GetById(int id) =>
        _expenses.FirstOrDefault(e => e.Id == id);

    public Expense Create(CreateExpenseRequest request)
    {
        var expense = new Expense
        {
            Id = _nextId++,
            Description = request.Description,
            Amount = request.Amount,
            Category = request.Category,
            Date = request.Date ?? DateTime.UtcNow
        };

        _expenses.Add(expense);
        return expense;
    }

    public Expense? Update(int id, CreateExpenseRequest request)
    {
        var expense = GetById(id);
        if (expense is null) return null;

        expense.Description = request.Description;
        expense.Amount = request.Amount;
        expense.Category = request.Category;
        expense.Date = request.Date ?? expense.Date;

        return expense;
    }

    public bool Delete(int id)
    {
        var expense = GetById(id);
        if (expense is null) return false;

        _expenses.Remove(expense);
        return true;
    }

    public ExpenseSummary GetSummary()
    {
        return new ExpenseSummary
        {
            Total = _expenses.Sum(e => e.Amount),
            Count = _expenses.Count,
            ByCategory = _expenses
                .GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount))
        };
    }
}
