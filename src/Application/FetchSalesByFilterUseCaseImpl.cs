using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class FetchSalesByFilterUseCaseImpl(ISaleRepository repository) : IFetchSalesByFilterUseCase
{
    private readonly ISaleRepository _repository = repository;

    public async Task<IEnumerable<Sale>> ExecuteAsync(SaleFilter filter)
    {
        if (filter.StartDate.HasValue && filter.EndDate.HasValue)
        {
            return await _repository.GetByDateRangeAsync(filter.StartDate.Value, filter.EndDate.Value);
        }

        // Si no hay rango de fechas, podríamos usar FindAsync y convertirlo a lista
        var sales = new List<Sale>();
        await foreach (var sale in _repository.FindAsync(filter))
        {
            sales.Add(sale);
        }
        return sales;
    }
}
