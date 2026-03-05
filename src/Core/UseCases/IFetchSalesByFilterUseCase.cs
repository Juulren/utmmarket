using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for searching sales based on domain-driven criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Ejecuta la búsqueda de ventas filtrada por rango de fechas.
    /// </summary>
    /// <param name="filter">Filtro de ventas.</param>
    /// <returns>Lista de ventas encontradas.</returns>
    Task<IEnumerable<Sale>> ExecuteAsync(SaleFilter filter);
}
