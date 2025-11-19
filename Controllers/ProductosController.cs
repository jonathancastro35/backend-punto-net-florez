using Proyecto_florez.Data;
using Proyecto_florez.DTOs;
using Proyecto_florez.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Proyecto_florez.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> GetProductos()
        {
            var productos = await _context.Productos.ToListAsync();
            var productosDto = productos.Select(p => new ProductoDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Cantidad = p.Cantidad
            }).ToList();

            return Ok(productosDto);
        }

        // GET: api/Productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDTO>> GetProducto(int id)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p == null) return NotFound();

            var productoDto = new ProductoDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Cantidad = p.Cantidad
            };

            return Ok(productoDto);
        }

        // POST: api/Productos
        [HttpPost]
        public async Task<ActionResult<ProductoDTO>> PostProducto(CrearProductoDTO crearDto)
        {
            if (await _context.Productos.AnyAsync(p => p.Nombre == crearDto.Nombre))
                return Conflict("El nombre del producto ya existe.");

            var producto = new Producto
            {
                Nombre = crearDto.Nombre,
                Cantidad = crearDto.Cantidad
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            var productoDto = new ProductoDTO
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Cantidad = producto.Cantidad
            };

            return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, productoDto);
        }

        // PUT: api/Productos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, ActualizarProductoDTO actualizarDto)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            producto.Nombre = actualizarDto.Nombre;
            producto.Cantidad = actualizarDto.Cantidad;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (await _context.Productos.AnyAsync(p => p.Id != id && p.Nombre == actualizarDto.Nombre))
                    return Conflict("El nombre del producto ya existe.");
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Productos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
