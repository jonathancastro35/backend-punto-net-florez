using Proyecto_florez.DTOs;
using Proyecto_florez.Data;
using Proyecto_florez.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Proyecto_florez.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteDTO>>> GetClientes()
        {
            var clientes = await _context.Clientes.ToListAsync();

            // Mapear manualmente a DTO
            var clientesDto = clientes.Select(c => new ClienteDTO
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Apellidos = c.Apellidos,
                Correo = c.Correo
            }).ToList();

            return Ok(clientesDto);
        }

        // GET: api/Clientes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ClienteDTO>> GetCliente(int id)
        {
            var c = await _context.Clientes.FindAsync(id);
            if (c == null) return NotFound();

            var clienteDto = new ClienteDTO
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Apellidos = c.Apellidos,
                Correo = c.Correo
            };

            return Ok(clienteDto);
        }

        // POST: api/Clientes
        [HttpPost]
        public async Task<ActionResult<ClienteDTO>> PostCliente(CrearClienteDTO crearDto)
        {
            if (await _context.Clientes.AnyAsync(c => c.Correo == crearDto.Correo))
                return Conflict("El correo ya está registrado.");

            var cliente = new Cliente
            {
                Nombre = crearDto.Nombre,
                Apellidos = crearDto.Apellidos,
                Correo = crearDto.Correo,
                Password = crearDto.Password
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            var clienteDto = new ClienteDTO
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Apellidos = cliente.Apellidos,
                Correo = cliente.Correo
            };

            return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, clienteDto);
        }

        // PUT: api/Clientes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCliente(int id, ActualizarClienteDTO actualizarDto)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            // Mapear manualmente
            cliente.Nombre = actualizarDto.Nombre;
            cliente.Apellidos = actualizarDto.Apellidos;
            cliente.Correo = actualizarDto.Correo;
            cliente.Password = actualizarDto.Password;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (await _context.Clientes.AnyAsync(c => c.Id != id && c.Correo == actualizarDto.Correo))
                    return Conflict("El correo ya está registrado.");
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Clientes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
