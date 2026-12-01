using ExpenseAPI.Data;
using ExpenseAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ExpenseAPI.Services;

public sealed class ExpenseViewService(ExpenseDbContext context) : IExpenseViewService
{
    public async Task<IReadOnlyList<CategoryViewResponse>> GetCategoriesAsync(CancellationToken cancellationToken) =>
        await context.Categories.AsNoTracking()
            .OrderBy(category => category.Id)
            .Select(category => new CategoryViewResponse(category.Id, category.Name, category.Description))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SubCategoryListItemDto>> GetSubCategoriesAsync(CancellationToken cancellationToken) =>
        await context.SubCategories.AsNoTracking()
            .OrderBy(subCategory => subCategory.Id)
            .Select(subCategory => new SubCategoryListItemDto
            {
                Id = subCategory.Id,
                Name = subCategory.Name,
                Description = subCategory.Description,
                CategoryId = subCategory.CategoryId,
                CategoryName = subCategory.Category.Name
            })
            .ToListAsync(cancellationToken);

    public Task<ExpenseViewPageResponse> GetExpensesAsync(
        int offset, int limit, CancellationToken cancellationToken) =>
        GetPageAsync(ExpenseQueries.ListItems(context), offset, limit, cancellationToken);

    public Task<ExpenseViewPageResponse> SearchExpensesAsync(
        ExpenseSearchCriteria criteria, int offset, int limit, CancellationToken cancellationToken) =>
        GetPageAsync(ExpenseQueries.Search(ExpenseQueries.ListItems(context), criteria), offset, limit, cancellationToken);

    private static async Task<ExpenseViewPageResponse> GetPageAsync(
        IQueryable<ExpenseListItemDto> query, int offset, int limit, CancellationToken cancellationToken)
    {
        var items = await query
            .OrderByDescending(expense => expense.Date)
            .ThenByDescending(expense => expense.Id)
            .Skip(offset)
            .Take(limit + 1)
            .ToListAsync(cancellationToken);
        var hasMore = items.Count > limit;
        if (hasMore)
        {
            items.RemoveAt(items.Count - 1);
        }

        return new ExpenseViewPageResponse(items, offset, limit, hasMore);
    }

    public Task<ExpenseListItemDto?> GetExpenseAsync(int id, CancellationToken cancellationToken) =>
        ExpenseQueries.ListItems(context).FirstOrDefaultAsync(expense => expense.Id == id, cancellationToken);
}
