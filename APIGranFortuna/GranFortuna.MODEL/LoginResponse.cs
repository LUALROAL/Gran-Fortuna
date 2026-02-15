using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.MODEL
{
  public class LoginResponse
  {
    public int UsuarioId { get; set; }
    public required string Nombre { get; set; }
    public required string Email { get; set; }
    public required string Rol { get; set; }
    public required string Token { get; set; }
    public DateTime Expiration { get; set; }
  }
}
