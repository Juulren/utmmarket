namespace utmmarket.Core.Entities;

/// <summary>
/// Representa los estados válidos por los que puede transitar una venta.
/// </summary>
public enum SaleStatus : byte
{
    /// <summary>
    /// Venta iniciada pero no pagada.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Transacción finalizada y confirmada.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Venta revertida o cancelada por el usuario.
    /// </summary>
    Cancelled = 3
}
