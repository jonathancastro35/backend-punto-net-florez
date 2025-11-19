using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_florez.Models
{
    public class Producto
    {
        [Key]
        public int Id { get; set; } // Autoincremental por defecto en EF + MySQL

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        public int Cantidad { get; set; }

        // Propiedad de navegación (opcional)
        public ICollection<Compra>? Compras { get; set; }
    }
}




