using GranFortuna.BLL.Contrato;
using GranFortuna.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GranFortuna.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        [AllowAnonymous] // Público para que el frontend pueda cargar categorías
        public async Task<IActionResult> ObtenerTodas()
        {
            try
            {
                var categorias = await _categoriaService.ObtenerTodas();
                return Ok(new
                {
                    success = true,
                    data = categorias,
                    count = categorias.Count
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
                var categoria = await _categoriaService.ObtenerPorId(id);
                if (categoria == null)
                    return NotFound(new { success = false, message = "Categoría no encontrada" });

                return Ok(new { success = true, data = categoria });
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

        [HttpGet("tipo/{tipoCliente}")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerPorTipoCliente(string tipoCliente)
        {
            try
            {
                var categorias = await _categoriaService.ObtenerPorTipoCliente(tipoCliente);
                return Ok(new
                {
                    success = true,
                    data = categorias,
                    count = categorias.Count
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

        [HttpGet("activas")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerActivas()
        {
            try
            {
                var categorias = await _categoriaService.ObtenerActivas();
                return Ok(new
                {
                    success = true,
                    data = categorias,
                    count = categorias.Count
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
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CrearCategoria([FromBody] CategoriaCreateDto categoriaDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { success = false, message = "Datos inválidos" });

                var categoriaCreada = await _categoriaService.CrearCategoria(categoriaDto);
                return Ok(new
                {
                    success = true,
                    data = categoriaCreada,
                    message = "Categoría creada exitosamente"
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
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ActualizarCategoria(int id, [FromBody] CategoriaUpdateDto categoriaDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { success = false, message = "Datos inválidos" });

                var categoriaActualizada = await _categoriaService.ActualizarCategoria(id, categoriaDto);
                if (categoriaActualizada == null)
                    return NotFound(new { success = false, message = "Categoría no encontrada" });

                return Ok(new
                {
                    success = true,
                    data = categoriaActualizada,
                    message = "Categoría actualizada exitosamente"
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
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarCategoria(int id)
        {
            try
            {
                var resultado = await _categoriaService.EliminarCategoria(id);
                return Ok(new
                {
                    success = resultado,
                    message = resultado ? "Categoría eliminada" : "Categoría no encontrada"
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

        [HttpPatch("{id}/estado")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] bool activo)
        {
            try
            {
                var resultado = await _categoriaService.CambiarEstado(id, activo);
                return Ok(new
                {
                    success = resultado,
                    message = resultado ?
                        (activo ? "Categoría habilitada" : "Categoría deshabilitada") :
                        "Categoría no encontrada"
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
