using System.Globalization;
using System.Text.RegularExpressions;
using ExpenseAPI.DTOs;

namespace ExpenseAPI.Services;

public sealed record ExpenseSearchCriteria(
    string? Query, string? Name, string? Description, string? Category, string? Subcategory,
    DateTime? From, DateTime? To, bool ToExclusive)
{
    private static readonly Regex TimestampPattern = new(
        @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}(?::\d{2}(?:\.\d{1,7})?)?(?:Z|[+-]\d{2}:\d{2})?$",
        RegexOptions.CultureInvariant);
    private static readonly TimeSpan IstOffset = TimeSpan.FromMinutes(330);

    public static bool TryCreate(SearchExpensesRequest request, out ExpenseSearchCriteria? criteria, out string? error)
    {
        criteria = null;
        error = null;
        var query = Normalize(request.Query);
        var name = Normalize(request.Name);
        var description = Normalize(request.Description);
        var category = Normalize(request.Category);
        var subcategory = Normalize(request.Subcategory);
        var fromText = Normalize(request.From);
        var toText = Normalize(request.To);

        if (query is null && name is null && description is null && category is null &&
            subcategory is null && fromText is null && toText is null)
        {
            error = "Provide at least one search filter.";
            return false;
        }

        DateTime? from = null;
        DateTime? to = null;
        var toExclusive = false;
        if (fromText is not null)
        {
            if (!TryParseTimestamp(fromText, out var value, out _))
            {
                error = "From must be an ISO date or timestamp.";
                return false;
            }
            from = value;
        }

        if (toText is not null)
        {
            if (!TryParseTimestamp(toText, out var value, out var dateOnly))
            {
                error = "To must be an ISO date or timestamp.";
                return false;
            }

            if (dateOnly && value.Date != DateTime.MaxValue.Date)
            {
                value = value.AddDays(1);
                toExclusive = true;
            }
            else if (dateOnly)
            {
                value = DateTime.MaxValue;
            }
            to = value;
        }

        if (from.HasValue && to.HasValue &&
            (from.Value > to.Value || (toExclusive && from.Value == to.Value)))
        {
            error = "From must not be after To.";
            return false;
        }

        criteria = new ExpenseSearchCriteria(query, name, description, category, subcategory, from, to, toExclusive);
        return true;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool TryParseTimestamp(string value, out DateTime timestamp, out bool dateOnly)
    {
        dateOnly = DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date);
        if (dateOnly)
        {
            timestamp = date.ToDateTime(TimeOnly.MinValue);
            return true;
        }

        timestamp = default;
        if (!TimestampPattern.IsMatch(value))
        {
            return false;
        }

        var hasOffset = value.EndsWith('Z') || value.LastIndexOf('+') > 10 || value.LastIndexOf('-') > 10;
        if (hasOffset)
        {
            if (!DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var offsetTimestamp))
            {
                return false;
            }
            try
            {
                timestamp = offsetTimestamp.ToOffset(IstOffset).DateTime;
                return true;
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }
        }

        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out timestamp);
    }
}
