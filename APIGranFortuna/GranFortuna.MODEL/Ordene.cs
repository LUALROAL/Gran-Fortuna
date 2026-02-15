using System;
using System.Collections.Generic;

namespace GranFortuna.MODEL;

public partial class Ordene
{
    public int OrdenId { get; set; }

    public int MesaId { get; set; }

    public string? Estado { get; set; }

    public decimal? Total { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaCierre { get; set; }

    public virtual ICollection<DetalleOrden> DetalleOrdens { get; set; } = new List<DetalleOrden>();

    public virtual Factura? Factura { get; set; }

    public virtual Mesa Mesa { get; set; } = null!;
}
