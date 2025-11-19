namespace Proyecto_florez.DTOs
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public int Cantidad { get; set; }
    }

    public class CrearProductoDTO
    {
        public string Nombre { get; set; } = null!;
        public int Cantidad { get; set; }
    }

    public class ActualizarProductoDTO
    {
        public string Nombre { get; set; } = null!;
        public int Cantidad { get; set; }
    }
}

