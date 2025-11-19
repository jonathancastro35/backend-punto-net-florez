namespace Proyecto_florez.DTOs
{
    public class CompraDTO
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = "";
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = "";
        public int Cantidad { get; set; }  // NUEVO
    }

    public class CrearCompraDTO
    {
        public int ProductoId { get; set; }
        public int ClienteId { get; set; }
        public int Cantidad { get; set; } // NUEVO
    }

}


