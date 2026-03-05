using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task ExecuteAsync(int id, SaleStatus status, CancellationToken ct = default)
    {
        var existing = await repository.GetByIdAsync(id, ct);
        if (existing is null)
            throw new KeyNotFoundException($"Venta con ID {id} no encontrada.");

        existing.Status = status;
        await repository.UpdateAsync(existing, ct);
    }
}
