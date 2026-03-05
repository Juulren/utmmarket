namespace utmmarket.Core.Repositories;

using utmmarket.Core.Entities;

/// <summary>
/// Criteria for searching and filtering sales transactions.
/// Uses C# 14 "field" keyword for concise property validation.
/// </summary>
public sealed record SaleFilter
{
    public string? Folio { get; init; }
    public SaleStatus? Status { get; init; }
    public decimal? MinTotal { get; init; }
    public decimal? MaxTotal { get; init; }

    public DateTime? StartDate { get; init; }

    public DateTime? EndDate
    {
        get => field;
        init => field = (value < StartDate) 
            ? throw new ArgumentException("End date cannot be earlier than start date.") 
            : value;
    }
}
