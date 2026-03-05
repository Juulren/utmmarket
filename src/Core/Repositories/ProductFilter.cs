namespace utmmarket.Core.Repositories;

/// <summary>
/// Criterios de búsqueda y filtrado para productos.
/// Diseñado como un record para inmutabilidad y compatibilidad con Native AOT.
/// </summary>
public sealed record ProductFilter
{
    public string? Name { get; init; }
    public string? SKU { get; init; }
    public string? Brand { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool? OnlyWithStock { get; init; }
}
