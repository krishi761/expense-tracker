using ExpenseAPI.DTOs;

namespace ExpenseAPI.Services;

public interface IExpenseViewService
{
    Task<IReadOnlyList<CategoryViewResponse>> GetCategoriesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<SubCategoryListItemDto>> GetSubCategoriesAsync(CancellationToken cancellationToken);
    Task<ExpenseViewPageResponse> GetExpensesAsync(int offset, int limit, CancellationToken cancellationToken);
    Task<ExpenseViewPageResponse> SearchExpensesAsync(ExpenseSearchCriteria criteria, int offset, int limit, CancellationToken cancellationToken);
    Task<ExpenseListItemDto?> GetExpenseAsync(int id, CancellationToken cancellationToken);
}
