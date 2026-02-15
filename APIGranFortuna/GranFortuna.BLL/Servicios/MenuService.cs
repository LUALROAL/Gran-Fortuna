using GranFortuna.BLL.Contrato;
using GranFortuna.DAL.Contrato;
using GranFortuna.DTO;
using GranFortuna.MODEL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.BLL.Servicios
{
    public class MenuService : IMenuService
    {
        private readonly IMenuRepository _menuRepository;

        public MenuService(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        public async Task<List<MenuDto>> ObtenerTodos()
        {
            var menusQuery = await _menuRepository.Consultar(); // esto es IQueryable
            var menus = await menusQuery.ToListAsync(); // 👈 materializa aquí

            return menus.Select(m => new MenuDto
            {
                MenuId = m.MenuId,
                Nombre = m.Nombre,
                Descripcion = m.Descripcion,
                Precio = m.Precio,
                CategoriaId = m.CategoriaId,
                CategoriaNombre = m.Categoria?.Nombre,
                ImagenUrl = m.ImagenUrl,
                Disponible = m.Disponible,
                FechaCreacion = m.FechaCreacion
            }).ToList();
        }

        public async Task<MenuDto> ObtenerPorId(int id)
        {
            var menu = await _menuRepository.Obtener(id);
            if (menu == null) return null;

            return new MenuDto
            {
                MenuId = menu.MenuId,
                Nombre = menu.Nombre,
                Descripcion = menu.Descripcion,
                Precio = menu.Precio,
                CategoriaId = menu.CategoriaId,
                CategoriaNombre = menu.Categoria?.Nombre,
                ImagenUrl = menu.ImagenUrl,
                Disponible = menu.Disponible,
                FechaCreacion = menu.FechaCreacion
            };
        }

        public async Task<List<MenuDto>> ObtenerPorCategoria(int categoriaId)
        {
            var menus = await _menuRepository.ObtenerPorCategoria(categoriaId);
            return menus.Select(m => new MenuDto
            {
                MenuId = m.MenuId,
                Nombre = m.Nombre,
                Descripcion = m.Descripcion,
                Precio = m.Precio,
                CategoriaId = m.CategoriaId,
                CategoriaNombre = m.Categoria?.Nombre,
                ImagenUrl = m.ImagenUrl,
                Disponible = m.Disponible,
                FechaCreacion = m.FechaCreacion
            }).ToList();
        }

        public async Task<List<MenuDto>> ObtenerDisponibles()
        {
            var menus = await _menuRepository.ObtenerDisponibles();
            return menus.Select(m => new MenuDto
            {
                MenuId = m.MenuId,
                Nombre = m.Nombre,
                Descripcion = m.Descripcion,
                Precio = m.Precio,
                CategoriaId = m.CategoriaId,
                CategoriaNombre = m.Categoria?.Nombre,
                ImagenUrl = m.ImagenUrl,
                Disponible = m.Disponible,
                FechaCreacion = m.FechaCreacion
            }).ToList();
        }

        public async Task<MenuDto> CrearMenu(MenuCreateDto menuDto)
        {
            var menu = new Menu
            {
                Nombre = menuDto.Nombre,
                Descripcion = menuDto.Descripcion,
                Precio = menuDto.Precio,
                CategoriaId = menuDto.CategoriaId,
                ImagenUrl = menuDto.ImagenUrl,
                Disponible = menuDto.Disponible,
                FechaCreacion = DateTime.Now
            };

            var menuCreado = await _menuRepository.Crear(menu);

            return new MenuDto
            {
                MenuId = menuCreado.MenuId,
                Nombre = menuCreado.Nombre,
                Descripcion = menuCreado.Descripcion,
                Precio = menuCreado.Precio,
                CategoriaId = menuCreado.CategoriaId,
                ImagenUrl = menuCreado.ImagenUrl,
                Disponible = menuCreado.Disponible,
                FechaCreacion = menuCreado.FechaCreacion
            };
        }

        public async Task<MenuDto> ActualizarMenu(int id, MenuUpdateDto menuDto)
        {
            var menu = await _menuRepository.Obtener(id);
            if (menu == null) return null;

            menu.Nombre = menuDto.Nombre;
            menu.Descripcion = menuDto.Descripcion;
            menu.Precio = menuDto.Precio;
            menu.CategoriaId = menuDto.CategoriaId;
            menu.ImagenUrl = menuDto.ImagenUrl;
            menu.Disponible = menuDto.Disponible;

            await _menuRepository.Editar(menu);

            return new MenuDto
            {
                MenuId = menu.MenuId,
                Nombre = menu.Nombre,
                Descripcion = menu.Descripcion,
                Precio = menu.Precio,
                CategoriaId = menu.CategoriaId,
                ImagenUrl = menu.ImagenUrl,
                Disponible = menu.Disponible,
                FechaCreacion = menu.FechaCreacion
            };
        }

        public async Task<bool> EliminarMenu(int id)
        {
            return await _menuRepository.Eliminar(id);
        }

        public async Task<bool> CambiarDisponibilidad(int menuId, bool disponible)
        {
            return await _menuRepository.CambiarDisponibilidad(menuId, disponible);
        }
    }
}
