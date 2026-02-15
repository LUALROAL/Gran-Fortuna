using GranFortuna.DAL.Contrato;
using GranFortuna.DAL.DBContext;
using GranFortuna.MODEL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.DAL.Repositorios
{
    public class CategoriaRepository : GenericRepository<CategoriasMenu>, ICategoriaRepository
    {
        private readonly GranFortunaContext _context;

        public CategoriaRepository(GranFortunaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoriasMenu>> ObtenerPorTipoCliente(string tipoCliente)
        {
            return await _context.CategoriasMenus
                .Where(c => c.TipoCliente == tipoCliente && c.Activo)
                .ToListAsync();
        }

        public async Task<IEnumerable<CategoriasMenu>> ObtenerActivas()
        {
            return await _context.CategoriasMenus
                .Where(c => c.Activo)
                .ToListAsync();
        }

        public async Task<bool> CambiarEstado(int categoriaId, bool activo)
        {
            var categoria = await _context.CategoriasMenus.FindAsync(categoriaId);
            if (categoria == null) return false;

            categoria.Activo = activo;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}