using ExpenseAPI.DTOs;
using ExpenseAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseAPI.Data;

public static class ExpenseQueries
{
    public static IQueryable<ExpenseListItemDto> ListItems(ExpenseDbContext context) =>
        from expense in context.Expenses.AsNoTracking()
        join category in context.Categories.AsNoTracking() on expense.CategoryId equals category.Id
        join subCategory in context.SubCategories.AsNoTracking() on expense.SubCategoryId equals subCategory.Id
        select new ExpenseListItemDto
        {
            Id = expense.Id,
            Name = expense.Name,
            Description = expense.Description,
            Amount = expense.Amount,
            Date = expense.Date,
            CategoryId = expense.CategoryId,
            SubCategoryId = expense.SubCategoryId,
            CategoryName = category.Name,
            SubCategoryName = subCategory.Name
        };

    public static IQueryable<ExpenseListItemDto> Search(
        IQueryable<ExpenseListItemDto> expenses, ExpenseSearchCriteria criteria)
    {
        if (criteria.Query is not null)
        {
            var value = criteria.Query.ToLowerInvariant();
            expenses = expenses.Where(expense =>
                expense.Name.ToLower().Contains(value) ||
                expense.Description.ToLower().Contains(value) ||
                expense.CategoryName.ToLower().Contains(value) ||
                expense.SubCategoryName.ToLower().Contains(value));
        }
        if (criteria.Name is not null)
        {
            var value = criteria.Name.ToLowerInvariant();
            expenses = expenses.Where(expense => expense.Name.ToLower().Contains(value));
        }
        if (criteria.Description is not null)
        {
            var value = criteria.Description.ToLowerInvariant();
            expenses = expenses.Where(expense => expense.Description.ToLower().Contains(value));
        }
        if (criteria.Category is not null)
        {
            var value = criteria.Category.ToLowerInvariant();
            expenses = expenses.Where(expense => expense.CategoryName.ToLower().Contains(value));
        }
        if (criteria.Subcategory is not null)
        {
            var value = criteria.Subcategory.ToLowerInvariant();
            expenses = expenses.Where(expense => expense.SubCategoryName.ToLower().Contains(value));
        }
        if (criteria.From.HasValue)
        {
            expenses = expenses.Where(expense => expense.Date >= criteria.From.Value);
        }
        if (criteria.To.HasValue)
        {
            expenses = criteria.ToExclusive
                ? expenses.Where(expense => expense.Date < criteria.To.Value)
                : expenses.Where(expense => expense.Date <= criteria.To.Value);
        }
        return expenses;
    }
}
