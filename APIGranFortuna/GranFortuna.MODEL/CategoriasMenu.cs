// GranFortuna.MODEL/CategoriasMenu.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GranFortuna.MODEL
{
    [Table("CategoriasMenu")]
    public class CategoriasMenu
    {
        [Key]
        public int CategoriaId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(255)]
        public string Descripcion { get; set; }

        [Required]
        [MaxLength(50)]
        public string TipoCliente { get; set; }

        public bool Activo { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Menu> Menus { get; set; }
    }
}