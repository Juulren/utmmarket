using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Caso de uso para alertar sobre productos con bajo stock.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Ejecuta la alerta de stock bajo.
    /// </summary>
    /// <param name="threshold">El umbral de stock bajo.</param>
    /// <returns>Flujo asíncrono de productos con stock bajo.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold);
}
