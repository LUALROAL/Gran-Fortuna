using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.MODEL
{
  public class UsuarioCreateDto
  {
    public required string Nombre { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public string Rol { get; set; } = "Administrador";
  }
}
