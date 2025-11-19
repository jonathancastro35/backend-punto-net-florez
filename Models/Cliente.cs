using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_florez.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; } // Autoincremental

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string Apellidos { get; set; } = "";

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Correo { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string Password { get; set; } = "";

        // Propiedad de navegación (opcional)
        public ICollection<Compra>? Compras { get; set; }
    }
}




