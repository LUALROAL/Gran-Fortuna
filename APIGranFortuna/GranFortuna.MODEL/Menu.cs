// GranFortuna.MODEL/Menu.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GranFortuna.MODEL
{
    [Table("Menus")]
    public class Menu
    {
        [Key]
        public int MenuId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; }

        [MaxLength(500)]
        public string Descripcion { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Required]
        public int CategoriaId { get; set; }

        [MaxLength(500)]
        public string ImagenUrl { get; set; }

        public bool Disponible { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CategoriaId")]
        public virtual CategoriasMenu Categoria { get; set; }

        public virtual ICollection<DetalleOrden> DetalleOrdens { get; set; }
    }
}