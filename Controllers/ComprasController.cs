using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_florez.Data;
using Proyecto_florez.DTOs;
using Proyecto_florez.Models;

namespace Proyecto_florez.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComprasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComprasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Compras
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompraDTO>>> GetCompras()
        {
            var compras = await _context.Compras
                .Include(c => c.Producto)
                .Include(c => c.Cliente)
                .ToListAsync();

            var comprasDto = compras.Select(c => new CompraDTO
            {
                Id = c.Id,
                ProductoId = c.ProductoId,
                ProductoNombre = c.Producto != null ? c.Producto.Nombre : "Desconocido",
                ClienteId = c.ClienteId,
                ClienteNombre = c.Cliente != null ? $"{c.Cliente.Nombre} {c.Cliente.Apellidos}" : "Desconocido",
                Cantidad = c.Cantidad
            }).ToList();

            return Ok(comprasDto);
        }



        // GET: api/Compras/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CompraDTO>> GetCompra(int id)
        {
            var compra = await _context.Compras
                .Include(c => c.Producto)
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (compra == null)
                return NotFound();

            var compraDto = new CompraDTO
            {
                Id = compra.Id,
                ProductoId = compra.ProductoId,
                ProductoNombre = compra.Producto != null ? compra.Producto.Nombre : "Desconocido",
                ClienteId = compra.ClienteId,
                ClienteNombre = compra.Cliente != null ? $"{compra.Cliente.Nombre} {compra.Cliente.Apellidos}" : "Desconocido",
                Cantidad = compra.Cantidad // ✅ Incluimos la cantidad
            };

            return Ok(compraDto);
        }


        [HttpPost]
        public async Task<ActionResult<CompraDTO>> PostCompra(CrearCompraDTO crearDto)
        {
            var producto = await _context.Productos.FindAsync(crearDto.ProductoId);
            var cliente = await _context.Clientes.FindAsync(crearDto.ClienteId);

            if (producto == null) return NotFound("Producto no encontrado");
            if (cliente == null) return NotFound("Cliente no encontrado");

            // Validar stock
            if (crearDto.Cantidad > producto.Cantidad)
                return BadRequest("La cantidad supera el stock disponible");

            // Crear compra
            var compra = new Compra
            {
                ProductoId = crearDto.ProductoId,
                ClienteId = crearDto.ClienteId,
                Cantidad = crearDto.Cantidad
            };

            // Actualizar stock
            producto.Cantidad -= crearDto.Cantidad;

            _context.Compras.Add(compra);
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();

            // Devolver DTO (sin ciclos)
            var compraDto = new CompraDTO
            {
                Id = compra.Id,
                ProductoId = producto.Id,
                ProductoNombre = producto.Nombre,
                ClienteId = cliente.Id,
                ClienteNombre = $"{cliente.Nombre} {cliente.Apellidos}",
                Cantidad = compra.Cantidad
            };

            return CreatedAtAction("GetCompra", new { id = compra.Id }, compraDto);
        }




        // DELETE: api/Compras/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompra(int id)
        {
            var compra = await _context.Compras.FindAsync(id);
            if (compra == null) return NotFound();

            var producto = await _context.Productos.FindAsync(compra.ProductoId);
            if (producto != null)
            {
                producto.Cantidad += compra.Cantidad; // Devolver stock
                _context.Productos.Update(producto);
            }

            _context.Compras.Remove(compra);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        // PUT: api/Compras/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCompra(int id, CrearCompraDTO actualizarDto)
        {
            var compra = await _context.Compras.FindAsync(id);
            if (compra == null)
                return NotFound();

            var productoViejo = await _context.Productos.FindAsync(compra.ProductoId);
            var productoNuevo = await _context.Productos.FindAsync(actualizarDto.ProductoId);
            var cliente = await _context.Clientes.FindAsync(actualizarDto.ClienteId);

            if (productoNuevo == null) return NotFound("Producto no encontrado.");
            if (cliente == null) return NotFound("Cliente no encontrado.");

            // Reponer stock del producto original
            productoViejo!.Cantidad += compra.Cantidad;

            // Validar stock del nuevo producto
            if (actualizarDto.Cantidad > productoNuevo.Cantidad)
                return BadRequest("La cantidad supera el stock disponible del producto seleccionado.");

            // Restar stock del nuevo producto
            productoNuevo.Cantidad -= actualizarDto.Cantidad;

            // Actualizar compra
            compra.ProductoId = actualizarDto.ProductoId;
            compra.ClienteId = actualizarDto.ClienteId;
            compra.Cantidad = actualizarDto.Cantidad;

            _context.Productos.Update(productoViejo);
            _context.Productos.Update(productoNuevo);
            _context.Compras.Update(compra);

            await _context.SaveChangesAsync();

            return NoContent();
        }





    }
}
