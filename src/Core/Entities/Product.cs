namespace utmmarket.Core.Entities;

/// <summary>
/// Representa un producto físico en el inventario de UTM Market.
/// </summary>
/// <param name="productId">Identificador único del producto.</param>
/// <param name="name">Nombre descriptivo del producto.</param>
/// <param name="sku">Stock Keeping Unit (Código EAN-13).</param>
public sealed class Product(int productId, string name, string sku)
{
    public int ProductID => productId;
    public string Name => name;
    public string SKU => sku;
    public string? Brand { get; init; }

    /// <summary>
    /// Precio unitario del producto. No permite valores negativos.
    /// </summary>
    public decimal Price
    {
        get => field;
        set => field = value >= 0 ? value : throw new ArgumentException("El precio no puede ser negativo.");
    }

    /// <summary>
    /// Existencias disponibles en almacén. No permite valores negativos.
    /// </summary>
    public int Stock
    {
        get => field;
        set => field = value >= 0 ? value : throw new ArgumentException("El stock no puede ser negativo.");
    }
}
