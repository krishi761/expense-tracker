using ExpenseAPI.DTOs;
using ExpenseAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseAPI.Controllers;

[ApiController]
[Route("api/expenseview")]
public sealed class ExpenseViewController(IExpenseViewService view) : ControllerBase
{
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryViewResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryViewResponse>>> GetCategories(CancellationToken cancellationToken) =>
        Ok(await view.GetCategoriesAsync(cancellationToken));

    [HttpGet("subcategories")]
    [ProducesResponseType(typeof(IReadOnlyList<SubCategoryListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SubCategoryListItemDto>>> GetSubCategories(CancellationToken cancellationToken) =>
        Ok(await view.GetSubCategoriesAsync(cancellationToken));

    [HttpGet("expenses")]
    [ProducesResponseType(typeof(ExpenseViewPageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExpenseViewPageResponse>> GetExpenses(
        [FromQuery] int offset = 0, [FromQuery] int limit = 20, CancellationToken cancellationToken = default)
    {
        if (offset < 0 || limit is < 1 or > 20)
        {
            return BadRequest("Offset must be non-negative and limit must be between 1 and 20.");
        }

        return Ok(await view.GetExpensesAsync(offset, limit, cancellationToken));
    }

    [HttpGet("expenses/{id:int}")]
    [ProducesResponseType(typeof(ExpenseListItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExpenseListItemDto>> GetExpense(int id, CancellationToken cancellationToken)
    {
        var expense = await view.GetExpenseAsync(id, cancellationToken);
        return expense is null ? NotFound() : Ok(expense);
    }

    [HttpGet("expenses/search")]
    [ProducesResponseType(typeof(ExpenseViewPageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExpenseViewPageResponse>> SearchExpenses(
        [FromQuery] SearchExpensesRequest request, CancellationToken cancellationToken)
    {
        if (!ExpenseSearchCriteria.TryCreate(request, out var criteria, out var error))
        {
            return BadRequest(new ProblemDetails { Status = 400, Title = "Invalid search criteria", Detail = error });
        }

        return Ok(await view.SearchExpensesAsync(criteria!, request.Offset, request.Limit, cancellationToken));
    }
}
