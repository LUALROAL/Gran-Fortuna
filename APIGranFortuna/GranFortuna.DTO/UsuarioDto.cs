using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.DTO
{
    public class UsuarioDto
    {
    public int UsuarioId { get; set; }
    public required string Nombre { get; set; }
    public required string Email { get; set; }
    public required string Rol { get; set; }
    public DateTime FechaCreacion { get; set; }
    public bool Activo { get; set; }
  }
}
