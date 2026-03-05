using utmmarket.Core.Entities;

namespace utmmarket.Core.Repositories;

/// <summary>
/// Repository contract for managing Sales aggregate roots.
/// Optimized for .NET 10 high-performance streaming and Native AOT compatibility.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales from the system using asynchronous streaming.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An async stream of <see cref="Sale"/> aggregate roots.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a specific sale by its unique database identifier, including all its details.
    /// </summary>
    /// <param name="id">The unique ID of the sale.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The <see cref="Sale"/> aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a specific sale by its unique Folio (Business ID).
    /// </summary>
    /// <param name="folio">The unique business folio.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The <see cref="Sale"/> aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByFolioAsync(string folio, CancellationToken cancellationToken = default);

    /// <summary>
    /// Recupera las ventas en un período específico.
    /// </summary>
    /// <param name="start">Fecha de inicio.</param>
    /// <param name="end">Fecha de fin.</param>
    /// <returns>Lista de ventas encontradas.</returns>
    Task<IEnumerable<Sale>> GetByDateRangeAsync(DateTime start, DateTime end);

    /// <summary>
    /// Searches for sales that match the specified criteria.
    /// </summary>
    /// <param name="filter">Search criteria.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An async stream of filtered <see cref="Sale"/> aggregates.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new sale aggregate into the database.
    /// </summary>
    /// <param name="sale">The domain sale object to persist.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted <see cref="Sale"/> with its assigned identity.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale aggregate (e.g., status changes or detail modifications).
    /// </summary>
    /// <param name="sale">The sale object with updated data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels an existing sale and updates inventory accordingly.
    /// </summary>
    /// <param name="id">The unique ID of the sale to cancel.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task CancelAsync(int id, CancellationToken cancellationToken = default);
}
