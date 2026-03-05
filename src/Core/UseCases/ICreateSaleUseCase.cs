using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for orchestrating the creation and persistence of a new sale transaction.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the creation of a sale.
    /// </summary>
    /// <param name="sale">The sale aggregate root to be created.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The persisted <see cref="Sale"/> with its assigned identity.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default);
}
