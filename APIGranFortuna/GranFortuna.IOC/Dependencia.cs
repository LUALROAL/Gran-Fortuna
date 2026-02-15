using GranFortuna.BLL.Contrato;
using GranFortuna.BLL.Servicios;
using GranFortuna.DAL.Contrato;
using GranFortuna.DAL.DBContext;
using GranFortuna.DAL.Repositories;
using GranFortuna.DAL.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencias(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<GranFortunaContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("cadenaConexionSQL"));
            });

            // Repositories
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IMenuRepository, MenuRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            // Services
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<ICategoriaService, CategoriaService>();


            // Aquí puedes agregar más repositorios y servicios según los vayas creando
            // services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            // services.AddScoped<ICategoriaService, CategoriaService>();
        }
    }
}
