using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for retrieving a specific sale by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a single sale aggregate.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The <see cref="Sale"/> aggregate if found; otherwise, null.</returns>
    Task<Sale?> ExecuteAsync(int id, CancellationToken ct = default);
}
