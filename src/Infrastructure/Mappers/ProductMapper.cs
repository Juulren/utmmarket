using utmmarket.Core.Entities;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Mappers;

/// <summary>
/// Mapeador estático de alto rendimiento para la entidad Producto.
/// Implementado mediante métodos de extensión para garantizar compatibilidad total con Native AOT.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Transforma una entidad de base de datos <see cref="ProductoEntity"/> al modelo de dominio <see cref="Product"/>.
    /// </summary>
    /// <param name="entity">Entidad de persistencia.</param>
    /// <returns>Instancia de dominio de <see cref="Product"/>.</returns>
    /// <exception cref="ArgumentNullException">Se lanza si la entidad es nula.</exception>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Product(entity.ProductoID, entity.Nombre, entity.SKU)
        {
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };
    }

    /// <summary>
    /// Transforma un objeto de dominio <see cref="Product"/> a la entidad de persistencia <see cref="ProductoEntity"/>.
    /// </summary>
    /// <param name="product">Objeto de dominio.</param>
    /// <returns>Entidad de base de datos <see cref="ProductoEntity"/>.</returns>
    /// <exception cref="ArgumentNullException">Se lanza si el producto es nulo.</exception>
    public static ProductoEntity ToEntity(this Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductoEntity(product.ProductID, product.SKU)
        {
            Nombre = product.Name,
            Marca = product.Brand,
            Precio = product.Price,
            Stock = product.Stock
        };
    }
}
