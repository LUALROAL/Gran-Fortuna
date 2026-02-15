using System;
using System.Collections.Generic;

namespace GranFortuna.MODEL;

public partial class Factura
{
    public int FacturaId { get; set; }

    public int OrdenId { get; set; }

    public string NumeroFactura { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal Impuesto { get; set; }

    public decimal Total { get; set; }

    public string MetodoPago { get; set; } = null!;

    public DateTime? FechaEmision { get; set; }

    public int UsuarioId { get; set; }

    public virtual Ordene Orden { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
