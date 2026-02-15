using GranFortuna.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.DAL.Contrato
{
    public interface ICategoriaRepository : IGenericRepository<CategoriasMenu>
    {
        Task<IEnumerable<CategoriasMenu>> ObtenerPorTipoCliente(string tipoCliente);
        Task<IEnumerable<CategoriasMenu>> ObtenerActivas();
        Task<bool> CambiarEstado(int categoriaId, bool activo);
    }
}
