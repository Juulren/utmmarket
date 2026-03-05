using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for performing granular updates to the status of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the status update for a specific sale.
    /// </summary>
    /// <param name="id">The sale identifier.</param>
    /// <param name="status">The new <see cref="SaleStatus"/> to apply.</param>
    /// <param name="ct">Cancellation token.</param>
    Task ExecuteAsync(int id, SaleStatus status, CancellationToken ct = default);
}
