namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Representa la cabecera de una transacción comercial en dbo.Venta.
/// Diseñada para alto rendimiento y compatibilidad con Trimming agresivo.
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    public int VentaID { get; init; } = ventaId;

    public string Folio { get; init; } = folio;

    public DateTime FechaVenta { get; set; } = DateTime.Now;

    public int TotalArticulos
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(TotalArticulos), "El total de artículos no puede ser negativo.") 
            : value;
    }

    public decimal TotalVenta
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(TotalVenta), "El total de la venta no puede ser negativo.") 
            : value;
    }

    public byte Estatus
    {
        get => field;
        set => field = value is < 1 or > 3 
            ? throw new ArgumentOutOfRangeException(nameof(Estatus), "El estatus debe estar entre 1 y 3 (Pendiente, Completada, Cancelada).") 
            : value;
    }
}
