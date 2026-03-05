using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class FetchAllSalesUseCaseImpl(ISaleRepository repository) : IFetchAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default)
        => repository.GetAllAsync(ct);
}
