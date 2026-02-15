using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace GranFortuna.DAL.Contrato
{
  public interface IGenericRepository<T> where T : class
  {
    Task<T> Obtener(int id);
    Task<IQueryable<T>> Consultar();
    Task<T> Crear(T entidad);
    Task<bool> Editar(T entidad);
    Task<bool> Eliminar(int id);
    Task<IQueryable<T>> Consultar(Expression<Func<T, bool>> filtro = null);
  }
}
