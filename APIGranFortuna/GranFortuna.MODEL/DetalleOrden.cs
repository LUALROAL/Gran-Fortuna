using System;
using System.Collections.Generic;

namespace GranFortuna.MODEL;

public partial class DetalleOrden
{
    public int DetalleOrdenId { get; set; }

    public int OrdenId { get; set; }

    public int MenuId { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }

    public string? Comentarios { get; set; }

    public virtual Menu Menu { get; set; } = null!;

    public virtual Ordene Orden { get; set; } = null!;
}
