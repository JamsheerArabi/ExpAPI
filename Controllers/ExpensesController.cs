using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
// [Authorize]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Expense>> GetAll()
    {
        return Ok(_expenseService.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Expense> GetById(int id)
    {
        var expense = _expenseService.GetById(id);
        if (expense is null) return NotFound();

        return Ok(expense);
    }

    [HttpGet("summary")]
    public ActionResult<ExpenseSummary> GetSummary()
    {
        return Ok(_expenseService.GetSummary());
    }

    [HttpPost]
    public ActionResult<Expense> Create([FromBody] CreateExpenseRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var expense = _expenseService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = expense.Id }, expense);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Expense> Update(int id, [FromBody] CreateExpenseRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var expense = _expenseService.Update(id, request);
        if (expense is null) return NotFound();

        return Ok(expense);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _expenseService.Delete(id);
        if (!deleted) return NotFound();

        return NoContent();
    }
}
