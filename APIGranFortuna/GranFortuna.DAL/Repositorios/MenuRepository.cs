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
    public class MenuRepository : GenericRepository<Menu>, IMenuRepository
    {
        private readonly GranFortunaContext _context;

        public MenuRepository(GranFortunaContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Menu>> ObtenerPorCategoria(int categoriaId)
        {
            return await _context.Menus
                .Include(m => m.Categoria)
                .Where(m => m.CategoriaId == categoriaId && m.Disponible)
                .ToListAsync();
        }

        public async Task<IEnumerable<Menu>> ObtenerDisponibles()
        {
            return await _context.Menus
                .Include(m => m.Categoria)
                .Where(m => m.Disponible)
                .ToListAsync();
        }

        public async Task<bool> CambiarDisponibilidad(int menuId, bool disponible)
        {
            var menu = await _context.Menus.FindAsync(menuId);
            if (menu == null) return false;

            menu.Disponible = disponible;
            await _context.SaveChangesAsync();
            return true;
        }

        public override async Task<IQueryable<Menu>> Consultar()
        {
            return _context.Menus.Include(m => m.Categoria).AsQueryable();
        }
    }
}
