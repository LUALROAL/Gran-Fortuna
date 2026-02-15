using GranFortuna.BLL.Contrato;
using GranFortuna.MODEL;
using Microsoft.AspNetCore.Mvc;

namespace GranFortuna.API.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class AuthController : ControllerBase
  {
    private readonly IUsuarioService _usuarioService;

    public AuthController(IUsuarioService usuarioService)
    {
      _usuarioService = usuarioService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest login)
    {
      try
      {
        var resultado = await _usuarioService.Autenticar(login);
        return Ok(new
        {
          success = true,
          data = resultado,
          message = "Login exitoso"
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

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] UsuarioCreateDto usuarioDto)
    {
      try
      {
        var usuarioCreado = await _usuarioService.CrearUsuario(usuarioDto);
        return Ok(new
        {
          success = true,
          data = usuarioCreado,
          message = "Usuario creado exitosamente"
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
