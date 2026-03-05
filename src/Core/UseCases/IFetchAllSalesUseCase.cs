using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for retrieving all sales records using high-performance streaming.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the retrieval of all sales.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An async stream of <see cref="Sale"/> aggregate roots.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default);
}
