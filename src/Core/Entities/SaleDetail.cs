namespace utmmarket.Core.Entities;

/// <summary>
/// Desglose de un artículo individual dentro de una venta específica.
/// </summary>
/// <param name="product">Referencia obligatoria al producto vendido.</param>
/// <param name="quantity">Cantidad de artículos vendidos (mínimo 1).</param>
public sealed class SaleDetail(Product product, int quantity)
{
    /// <summary>
    /// Captura del precio unitario al momento de la venta para preservar el histórico.
    /// </summary>
    public decimal UnitPrice { get; init; } = product.Price;

    /// <summary>
    /// Cantidad de productos vendidos.
    /// </summary>
    public int Quantity { get; init; } = quantity >= 1 ? quantity : throw new ArgumentException("La cantidad debe ser al menos 1.");

    /// <summary>
    /// Referencia al producto original (opcional si se prefiere solo ProductID en el dominio).
    /// </summary>
    public Product Product => product;

    /// <summary>
    /// Cálculo del importe total para esta línea de detalle.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
