namespace ExpenseAPI.DTOs;

/// <summary>A category in the live expense view.</summary>
public sealed record CategoryViewResponse(int Id, string Name, string Description);

/// <summary>A page of expenses with their category and subcategory names.</summary>
public sealed record ExpenseViewPageResponse(
    IReadOnlyList<ExpenseListItemDto> Items, int Offset, int Limit, bool HasMore);
