using System;
using System.Collections.Generic;

namespace GranFortuna.MODEL;

public partial class Reporte
{
    public int ReporteId { get; set; }

    public string TipoReporte { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public int UsuarioId { get; set; }

    public DateTime? FechaGeneracion { get; set; }

    public string? RutaArchivo { get; set; }
}
