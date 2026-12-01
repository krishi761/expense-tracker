using System.ComponentModel.DataAnnotations;

namespace ExpenseAPI.DTOs;

/// <summary>Filters for finding expenses in the live expense view.</summary>
public sealed record SearchExpensesRequest
{
    [MaxLength(200)]
    public string? Query { get; init; }
    [MaxLength(200)]
    public string? Name { get; init; }
    [MaxLength(200)]
    public string? Description { get; init; }
    [MaxLength(200)]
    public string? Category { get; init; }
    [MaxLength(200)]
    public string? Subcategory { get; init; }
    [MaxLength(40)]
    public string? From { get; init; }
    [MaxLength(40)]
    public string? To { get; init; }
    [Range(0, int.MaxValue)]
    public int Offset { get; init; }
    [Range(1, 20)]
    public int Limit { get; init; } = 20;
}
