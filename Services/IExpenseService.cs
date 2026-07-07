using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public interface IExpenseService
{
    IEnumerable<Expense> GetAll();
    Expense? GetById(int id);
    Expense Create(CreateExpenseRequest request);
    Expense? Update(int id, CreateExpenseRequest request);
    bool Delete(int id);
    ExpenseSummary GetSummary();
}
