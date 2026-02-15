using GranFortuna.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.BLL.Contrato
{
    public interface IMenuService
    {
        Task<List<MenuDto>> ObtenerTodos();
        Task<MenuDto> ObtenerPorId(int id);
        Task<List<MenuDto>> ObtenerPorCategoria(int categoriaId);
        Task<List<MenuDto>> ObtenerDisponibles();
        Task<MenuDto> CrearMenu(MenuCreateDto menuDto);
        Task<MenuDto> ActualizarMenu(int id, MenuUpdateDto menuDto);
        Task<bool> EliminarMenu(int id);
        Task<bool> CambiarDisponibilidad(int menuId, bool disponible);
    }
}
