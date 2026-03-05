using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for retrieving the entire product catalog.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the retrieval of all products using asynchronous streaming.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An async stream of <see cref="Product"/> domain objects.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default);
}
