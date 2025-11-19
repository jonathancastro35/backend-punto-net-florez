using System.ComponentModel.DataAnnotations;

namespace Proyecto_florez.Models
{
    public class Compra
    {
        [Key]
        public int Id { get; set; } // Autoincremental

        // FK a Producto
        [Required]
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }  // Propiedad de navegación

        // FK a Cliente
        [Required]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }   // Propiedad de navegación

        // Cantidad comprada
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public int Cantidad { get; set; }
    }
}

