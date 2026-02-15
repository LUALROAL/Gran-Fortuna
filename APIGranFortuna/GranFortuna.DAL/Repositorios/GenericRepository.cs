using GranFortuna.DAL.Contrato;
using GranFortuna.DAL.DBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.DAL.Repositorios
{
  public class GenericRepository<T> : IGenericRepository<T> where T : class
  {
    private readonly GranFortunaContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(GranFortunaContext context)
    {
      _context = context;
      _dbSet = _context.Set<T>();
    }

    public async Task<IQueryable<T>> Consultar(Expression<Func<T, bool>> filtro = null)
    {
      IQueryable<T> query = _dbSet;
      if (filtro != null)
        query = query.Where(filtro);
      return query;
    }

    public async Task<T> Obtener(int id)
    {
      return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IQueryable<T>> Consultar()
    {
      return _dbSet.AsQueryable();
    }

    public async Task<T> Crear(T entidad)
    {
      try
      {
        _dbSet.Add(entidad);
        await _context.SaveChangesAsync();
        return entidad;
      }
      catch
      {
        throw;
      }
    }

    public async Task<bool> Editar(T entidad)
    {
      try
      {
        _dbSet.Update(entidad);
        await _context.SaveChangesAsync();
        return true;
      }
      catch
      {
        throw;
      }
    }

    public async Task<bool> Eliminar(int id)
    {
      try
      {
        var entidad = await _dbSet.FindAsync(id);
        if (entidad == null) return false;

        _dbSet.Remove(entidad);
        await _context.SaveChangesAsync();
        return true;
      }
      catch
      {
        throw;
      }
    }
  }
}

