using System;
using System.Collections.Generic;

namespace GranFortuna.MODEL;

public partial class Mesa
{
    public int MesaId { get; set; }

    public string NumeroMesa { get; set; } = null!;

    public int Capacidad { get; set; }

    public string? Estado { get; set; }

    public string? Ubicacion { get; set; }

    public virtual ICollection<Ordene> Ordenes { get; set; } = new List<Ordene>();
}
