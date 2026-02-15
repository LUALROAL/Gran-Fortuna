using GranFortuna.MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.DAL.Contrato
{
  public interface IUsuarioRepository : IGenericRepository<Usuario>
  {
    Task<Usuario> ObtenerPorEmail(string email);
  }
}
