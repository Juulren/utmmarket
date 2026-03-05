using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for filtering products based on dynamic criteria.
/// </summary>
public interface IFindProductsUseCase
{
    /// <summary>
    /// Executes a filtered search for products.
    /// </summary>
    /// <param name="filter">Search and filter criteria.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An async stream of <see cref="Product"/> domain objects.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default);
}
