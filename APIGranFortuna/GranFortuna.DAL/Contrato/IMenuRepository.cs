using GranFortuna.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.DAL.Contrato
{
    public interface IMenuRepository : IGenericRepository<Menu>
    {
        Task<IEnumerable<Menu>> ObtenerPorCategoria(int categoriaId);
        Task<IEnumerable<Menu>> ObtenerDisponibles();
        Task<bool> CambiarDisponibilidad(int menuId, bool disponible);
    }
}
