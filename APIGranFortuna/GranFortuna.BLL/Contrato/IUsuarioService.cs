using GranFortuna.DTO;
using GranFortuna.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.BLL.Contrato
{
  public interface IUsuarioService
  {
    Task<LoginResponse> Autenticar(LoginRequest login);
    Task<UsuarioDto> CrearUsuario(UsuarioCreateDto usuarioDto);
    Task<List<UsuarioDto>> ObtenerTodos();
    Task<bool> DesactivarUsuario(int id);
  }
}

