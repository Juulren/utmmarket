namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for performing atomic updates to a product's stock levels.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the stock update.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="newStock">The new quantity available in stock.</param>
    /// <param name="ct">Cancellation token.</param>
    Task ExecuteAsync(int id, int newStock, CancellationToken ct = default);
}
