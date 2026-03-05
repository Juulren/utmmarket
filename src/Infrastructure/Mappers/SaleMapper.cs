using utmmarket.Core.Entities;
using utmmarket.Infrastructure.Models.Data;
using System.Collections.Generic;
using System.Linq;

namespace utmmarket.Infrastructure.Mappers;

/// <summary>
/// Mapeador estático de alto rendimiento para el agregado de Ventas.
/// Orquesta la transformación profunda entre persistencia y dominio sin uso de reflexión.
/// </summary>
public static class SaleMapper
{
    /// <summary>
    /// Transforma una <see cref="VentaEntity"/> y sus detalles a un objeto de dominio <see cref="Sale"/>.
    /// </summary>
    /// <param name="ventaEntity">Cabecera de la venta desde la DB.</param>
    /// <param name="detallesEntities">Colección de detalles relacionados.</param>
    /// <param name="productResolver">Función para resolver el objeto Producto (Dominio) desde un ID.</param>
    /// <returns>Instancia de dominio <see cref="Sale"/>.</returns>
    public static Sale ToDomain(
        this VentaEntity ventaEntity, 
        IEnumerable<DetalleVentaEntity> detallesEntities,
        Func<int, Product> productResolver)
    {
        ArgumentNullException.ThrowIfNull(ventaEntity);
        ArgumentNullException.ThrowIfNull(detallesEntities);
        ArgumentNullException.ThrowIfNull(productResolver);

        var sale = new Sale(ventaEntity.VentaID, ventaEntity.Folio)
        {
            SaleDate = ventaEntity.FechaVenta,
            Status = (SaleStatus)ventaEntity.Estatus
        };

        foreach (var detalleEntity in detallesEntities)
        {
            var product = productResolver(detalleEntity.ProductoID);
            var detail = detalleEntity.ToDomain(product);
            sale.AddDetail(detail);
        }

        return sale;
    }

    /// <summary>
    /// Transforma un detalle de persistencia a uno de dominio.
    /// </summary>
    public static SaleDetail ToDomain(this DetalleVentaEntity entity, Product product)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(product);

        return new SaleDetail(product, entity.Cantidad)
        {
            UnitPrice = entity.PrecioUnitario
        };
    }

    /// <summary>
    /// Transforma un objeto de dominio <see cref="Sale"/> a su representación de persistencia.
    /// Devuelve una tupla con la cabecera y la lista de detalles.
    /// </summary>
    public static (VentaEntity Header, List<DetalleVentaEntity> Details) ToEntity(this Sale sale)
    {
        ArgumentNullException.ThrowIfNull(sale);

        var header = new VentaEntity(sale.SaleID, sale.Folio)
        {
            FechaVenta = sale.SaleDate,
            Estatus = (byte)sale.Status,
            TotalArticulos = sale.TotalItems,
            TotalVenta = sale.TotalSale
        };

        var details = sale.Details.Select(d => d.ToEntity(sale.SaleID)).ToList();

        return (header, details);
    }

    /// <summary>
    /// Transforma un detalle de dominio a uno de persistencia.
    /// </summary>
    public static DetalleVentaEntity ToEntity(this SaleDetail detail, int saleId)
    {
        ArgumentNullException.ThrowIfNull(detail);

        return new DetalleVentaEntity(0, saleId, detail.Product.ProductID)
        {
            PrecioUnitario = detail.UnitPrice,
            Cantidad = detail.Quantity,
            TotalDetalle = detail.TotalDetail
        };
    }
}
