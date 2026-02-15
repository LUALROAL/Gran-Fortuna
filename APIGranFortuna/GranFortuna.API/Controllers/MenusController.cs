// GranFortuna.API/Controllers/MenusController.cs
using GranFortuna.BLL.Contrato;
using GranFortuna.BLL.Servicios;
using GranFortuna.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GranFortuna.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class MenusController : ControllerBase
    {
        private readonly IMenuService _menuService;

        public MenusController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            try
            {
                var menus = await _menuService.ObtenerTodos();
                return Ok(new
                {
                    success = true,
                    data = menus,
                    count = menus.Count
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

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var menu = await _menuService.ObtenerPorId(id);
                if (menu == null)
                    return NotFound(new { success = false, message = "Menú no encontrado" });

                return Ok(new { success = true, data = menu });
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

        [HttpGet("categoria/{categoriaId}")]
        public async Task<IActionResult> ObtenerPorCategoria(int categoriaId)
        {
            try
            {
                var menus = await _menuService.ObtenerPorCategoria(categoriaId);
                return Ok(new
                {
                    success = true,
                    data = menus,
                    count = menus.Count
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

        [HttpGet("disponibles")]
        [AllowAnonymous] // Permitir acceso sin autenticación para clientes
        public async Task<IActionResult> ObtenerDisponibles()
        {
            try
            {
                var menus = await _menuService.ObtenerDisponibles();
                return Ok(new
                {
                    success = true,
                    data = menus,
                    count = menus.Count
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

        [HttpPost]
        public async Task<IActionResult> CrearMenu([FromBody] MenuCreateDto menuDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { success = false, message = "Datos inválidos" });

                var menuCreado = await _menuService.CrearMenu(menuDto);
                return Ok(new
                {
                    success = true,
                    data = menuCreado,
                    message = "Menú creado exitosamente"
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

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarMenu(int id, [FromBody] MenuUpdateDto menuDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { success = false, message = "Datos inválidos" });

                var menuActualizado = await _menuService.ActualizarMenu(id, menuDto);
                if (menuActualizado == null)
                    return NotFound(new { success = false, message = "Menú no encontrado" });

                return Ok(new
                {
                    success = true,
                    data = menuActualizado,
                    message = "Menú actualizado exitosamente"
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarMenu(int id)
        {
            try
            {
                var resultado = await _menuService.EliminarMenu(id);
                return Ok(new
                {
                    success = resultado,
                    message = resultado ? "Menú eliminado" : "Menú no encontrado"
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

        [HttpPatch("{id}/disponibilidad")]
        public async Task<IActionResult> CambiarDisponibilidad(int id, [FromBody] bool disponible)
        {
            try
            {
                var resultado = await _menuService.CambiarDisponibilidad(id, disponible);
                return Ok(new
                {
                    success = resultado,
                    message = resultado ?
                        (disponible ? "Menú habilitado" : "Menú deshabilitado") :
                        "Menú no encontrado"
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