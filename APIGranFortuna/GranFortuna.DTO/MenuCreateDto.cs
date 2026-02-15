using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GranFortuna.DTO
{
    public class MenuCreateDto
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int CategoriaId { get; set; }
        public string ImagenUrl { get; set; }
        public bool Disponible { get; set; } = true;
    }
}
