using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.DTO
{
    public class CategoriaCreateDto
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string TipoCliente { get; set; }
        public bool Activo { get; set; } = true;
    }
}
