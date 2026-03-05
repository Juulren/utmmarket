using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for retrieving a specific product by its identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a single product.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The <see cref="Product"/> if found; otherwise, null.</returns>
    Task<Product?> ExecuteAsync(int id, CancellationToken ct = default);
}
