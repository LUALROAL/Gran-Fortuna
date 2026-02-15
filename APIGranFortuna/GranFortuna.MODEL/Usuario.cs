// GranFortuna.MODEL/Usuario.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GranFortuna.MODEL
{
  [Table("Usuarios")]
  public class Usuario
  {
    [Key]
    public int UsuarioId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; }

    [Required]
    [MaxLength(255)]
    public string Email { get; set; }

    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; }

    [MaxLength(50)]
    public string Rol { get; set; } = "Administrador";

    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public bool Activo { get; set; } = true;

    // Navigation properties
    public virtual ICollection<Factura> Facturas { get; set; }
  }
}
