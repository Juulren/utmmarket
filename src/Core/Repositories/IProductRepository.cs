using utmmarket.Core.Entities;

namespace utmmarket.Core.Repositories;

/// <summary>
/// Contrato de repositorio para la gestión de persistencia de Productos.
/// Define operaciones asíncronas optimizadas para .NET 10 y Native AOT.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Obtiene todos los productos del catálogo mediante streaming.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de objetos de dominio <see cref="Product"/>.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Busca un producto por su identificador único de base de datos.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El producto si existe, de lo contrario null.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Busca un producto por su código único SKU.
    /// </summary>
    /// <param name="sku">Código SKU/EAN-13.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El producto si existe, de lo contrario null.</returns>
    Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default);

    /// <summary>
    /// Busca productos que coincidan con los criterios especificados.
    /// </summary>
    /// <param name="filter">Criterios de filtrado.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de productos filtrados.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Persiste un nuevo producto en el sistema.
    /// </summary>
    /// <param name="product">Objeto de dominio a insertar.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El ID generado para el nuevo producto.</returns>
    Task<int> AddAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Actualiza la información de un producto existente.
    /// </summary>
    /// <param name="product">Objeto de dominio con los cambios.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Realiza una actualización atómica del stock de un producto.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="newStock">Nueva cantidad disponible.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task UpdateStockAsync(int id, int newStock, CancellationToken ct = default);

    /// <summary>
    /// Elimina un producto del sistema.
    /// </summary>
    /// <param name="id">ID del producto a eliminar.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task DeleteAsync(int id, CancellationToken ct = default);
}
