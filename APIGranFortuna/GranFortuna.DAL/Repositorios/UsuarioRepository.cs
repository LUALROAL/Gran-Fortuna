// GranFortuna.DAL/Repositories/UsuarioRepository.cs
using GranFortuna.DAL.DBContext;
using GranFortuna.DAL.Repositorios;
using GranFortuna.MODEL;
using Microsoft.EntityFrameworkCore;
using GranFortuna.DAL.Contrato;

namespace GranFortuna.DAL.Repositories
{
  public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
  {
    private readonly GranFortunaContext _context;

    public UsuarioRepository(GranFortunaContext context) : base(context)
    {
      _context = context;
    }

    public async Task<Usuario> ObtenerPorEmail(string email)
    {
      return await _context.Usuarios
          .FirstOrDefaultAsync(u => u.Email == email);
    }
  }
}
