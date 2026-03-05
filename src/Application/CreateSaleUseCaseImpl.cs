using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class CreateSaleUseCaseImpl(ISaleRepository repository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default)
    {
        if (sale.Details.Count == 0)
            throw new InvalidOperationException("No se puede crear una venta sin artículos.");

        return await repository.AddAsync(sale, ct);
    }
}
