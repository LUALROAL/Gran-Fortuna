using GranFortuna.BLL.Contrato;
using GranFortuna.DAL.Contrato;
using GranFortuna.DTO;
using GranFortuna.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.BLL.Servicios
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<List<CategoriaDto>> ObtenerTodas()
        {
            var categorias = await _categoriaRepository.Consultar();
            return categorias.Select(c => new CategoriaDto
            {
                CategoriaId = c.CategoriaId,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                TipoCliente = c.TipoCliente,
                Activo = c.Activo
            }).ToList();
        }

        public async Task<CategoriaDto> ObtenerPorId(int id)
        {
            var categoria = await _categoriaRepository.Obtener(id);
            if (categoria == null) return null;

            return new CategoriaDto
            {
                CategoriaId = categoria.CategoriaId,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion,
                TipoCliente = categoria.TipoCliente,
                Activo = categoria.Activo
            };
        }

        public async Task<List<CategoriaDto>> ObtenerPorTipoCliente(string tipoCliente)
        {
            var categorias = await _categoriaRepository.ObtenerPorTipoCliente(tipoCliente);
            return categorias.Select(c => new CategoriaDto
            {
                CategoriaId = c.CategoriaId,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                TipoCliente = c.TipoCliente,
                Activo = c.Activo
            }).ToList();
        }

        public async Task<List<CategoriaDto>> ObtenerActivas()
        {
            var categorias = await _categoriaRepository.ObtenerActivas();
            return categorias.Select(c => new CategoriaDto
            {
                CategoriaId = c.CategoriaId,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                TipoCliente = c.TipoCliente,
                Activo = c.Activo
            }).ToList();
        }

        public async Task<CategoriaDto> CrearCategoria(CategoriaCreateDto categoriaDto)
        {
            var categoria = new CategoriasMenu
            {
                Nombre = categoriaDto.Nombre,
                Descripcion = categoriaDto.Descripcion,
                TipoCliente = categoriaDto.TipoCliente,
                Activo = categoriaDto.Activo
            };

            var categoriaCreada = await _categoriaRepository.Crear(categoria);

            return new CategoriaDto
            {
                CategoriaId = categoriaCreada.CategoriaId,
                Nombre = categoriaCreada.Nombre,
                Descripcion = categoriaCreada.Descripcion,
                TipoCliente = categoriaCreada.TipoCliente,
                Activo = categoriaCreada.Activo
            };
        }

        public async Task<CategoriaDto> ActualizarCategoria(int id, CategoriaUpdateDto categoriaDto)
        {
            var categoria = await _categoriaRepository.Obtener(id);
            if (categoria == null) return null;

            categoria.Nombre = categoriaDto.Nombre;
            categoria.Descripcion = categoriaDto.Descripcion;
            categoria.TipoCliente = categoriaDto.TipoCliente;
            categoria.Activo = categoriaDto.Activo;

            await _categoriaRepository.Editar(categoria);

            return new CategoriaDto
            {
                CategoriaId = categoria.CategoriaId,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion,
                TipoCliente = categoria.TipoCliente,
                Activo = categoria.Activo
            };
        }

        public async Task<bool> EliminarCategoria(int id)
        {
            return await _categoriaRepository.Eliminar(id);
        }

        public async Task<bool> CambiarEstado(int categoriaId, bool activo)
        {
            return await _categoriaRepository.CambiarEstado(categoriaId, activo);
        }
    }
}
