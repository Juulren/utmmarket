namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Representa la entidad Producto mapeada directamente de la tabla dbo.Producto.
/// Optimizado para Native AOT mediante el uso de C# 14 y sin reflexión.
/// </summary>
public partial class ProductoEntity(int productoId, string sku)
{
    public int ProductoID { get; init; } = productoId;

    public string SKU { get; init; } = sku;

    public string Nombre { get; set; } = string.Empty;

    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(Precio), "El precio no puede ser negativo.") 
            : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(Stock), "El stock no puede ser negativo.") 
            : value;
    }
}
