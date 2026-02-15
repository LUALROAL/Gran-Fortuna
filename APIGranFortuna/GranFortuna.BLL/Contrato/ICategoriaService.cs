using GranFortuna.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.BLL.Contrato
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> ObtenerTodas();
        Task<CategoriaDto> ObtenerPorId(int id);
        Task<List<CategoriaDto>> ObtenerPorTipoCliente(string tipoCliente);
        Task<List<CategoriaDto>> ObtenerActivas();
        Task<CategoriaDto> CrearCategoria(CategoriaCreateDto categoriaDto);
        Task<CategoriaDto> ActualizarCategoria(int id, CategoriaUpdateDto categoriaDto);
        Task<bool> EliminarCategoria(int id);
        Task<bool> CambiarEstado(int categoriaId, bool activo);
    }
}
