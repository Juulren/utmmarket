using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for updating an existing product's information.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the update of a product.
    /// </summary>
    /// <param name="product">The product with updated information.</param>
    /// <param name="ct">Cancellation token.</param>
    Task ExecuteAsync(Product product, CancellationToken ct = default);
}
