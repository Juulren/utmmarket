using System.Collections.Generic;
using System.Linq;

namespace utmmarket.Core.Entities;

/// <summary>
/// Representa el objeto agregador de la transacción de venta.
/// </summary>
/// <param name="saleId">ID de la venta.</param>
/// <param name="folio">Número único de transacción (Folio).</param>
public sealed class Sale(int saleId, string folio)
{
    public int SaleID => saleId;
    public string Folio => folio;
    
    /// <summary>
    /// Fecha de la venta, inicializada automáticamente al momento de creación.
    /// </summary>
    public DateTime SaleDate { get; init; } = DateTime.Now;

    /// <summary>
    /// Estatus actual de la venta (Pendiente, Completada o Cancelada).
    /// </summary>
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    /// <summary>
    /// Colección de detalles de la venta (Líneas de transacción).
    /// </summary>
    public List<SaleDetail> Details { get; init; } = [];

    /// <summary>
    /// Total acumulado de artículos en esta transacción.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Importe total de la venta sumando todos sus detalles.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);

    /// <summary>
    /// Método de dominio para añadir una línea de detalle.
    /// </summary>
    /// <param name="detail">Detalle a añadir.</param>
    public void AddDetail(SaleDetail detail) => Details.Add(detail);
}
