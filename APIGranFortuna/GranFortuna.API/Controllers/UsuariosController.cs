using GranFortuna.BLL.Contrato;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GranFortuna.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Administrador")]
  public class UsuariosController : ControllerBase
  {
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
      _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
      try
      {
        var usuarios = await _usuarioService.ObtenerTodos();
        return Ok(new
        {
          success = true,
          data = usuarios,
          count = usuarios.Count
        });
      }
      catch (Exception ex)
      {
        return StatusCode(500, new
        {
          success = false,
          message = "Error interno del servidor"
        });
      }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DesactivarUsuario(int id)
    {
      try
      {
        var resultado = await _usuarioService.DesactivarUsuario(id);
        return Ok(new
        {
          success = resultado,
          message = resultado ? "Usuario desactivado" : "Usuario no encontrado"
        });
      }
      catch (Exception ex)
      {
        return BadRequest(new
        {
          success = false,
          message = ex.Message
        });
      }
    }
  }
}
