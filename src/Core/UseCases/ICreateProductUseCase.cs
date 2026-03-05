using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for adding a new product to the system.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the creation of a new product.
    /// </summary>
    /// <param name="product">The product domain object to create.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The generated identifier for the new product.</returns>
    Task<int> ExecuteAsync(Product product, CancellationToken ct = default);
}
