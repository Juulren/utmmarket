namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Detalle de productos asociados a una venta en dbo.DetalleVenta.
/// Clase POCO parcial para extensión estática de mapeo.
/// </summary>
public partial class DetalleVentaEntity(int detalleId, int ventaId, int productoId)
{
    public int DetalleID { get; init; } = detalleId;

    public int VentaID { get; init; } = ventaId;

    public int ProductoID { get; init; } = productoId;

    public decimal PrecioUnitario
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(PrecioUnitario), "El precio unitario no puede ser negativo.") 
            : value;
    }

    public int Cantidad
    {
        get => field;
        set => field = value <= 0 
            ? throw new ArgumentOutOfRangeException(nameof(Cantidad), "La cantidad debe ser mayor a cero.") 
            : value;
    }

    public decimal TotalDetalle
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(TotalDetalle), "El total del detalle no puede ser negativo.") 
            : value;
    }
}
