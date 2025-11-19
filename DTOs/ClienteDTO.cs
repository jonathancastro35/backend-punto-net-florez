namespace Proyecto_florez.DTOs
{
    public class ClienteDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Correo { get; set; } = null!;
    }

    // DTO para crear un Cliente (sin Id)
    public class CrearClienteDTO
    {
        public string Nombre { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    // DTO para actualizar Cliente
    public class ActualizarClienteDTO
    {
        public string Nombre { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
