using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaApi.Data;
using TiendaApi.Models;

namespace TiendaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly TiendaDbContext _context;
        private readonly ILogger<ProductosController> _logger;

        public ProductosController(TiendaDbContext context, ILogger<ProductosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            try
            {
                return Ok(await _context.Productos.ToListAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos");
                return StatusCode(500, new { error = "Error al obtener los productos." });
            }
        }

        // GET: api/productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                    return NotFound(new { error = $"No existe un producto con id {id}." });

                return Ok(producto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener producto {Id}", id);
                return StatusCode(500, new { error = "Error al obtener el producto." });
            }
        }

        // POST: api/productos
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear producto");
                return StatusCode(500, new { error = "Error al crear el producto." });
            }
        }

        // PUT: api/productos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, Producto producto)
        {
            if (id != producto.Id)
                return BadRequest(new { error = "El id de la ruta no coincide con el del producto." });

            var existe = await _context.Productos.FindAsync(id);
            if (existe == null)
                return NotFound(new { error = $"No existe un producto con id {id}." });

            existe.Nombre = producto.Nombre;
            existe.Descripcion = producto.Descripcion;
            existe.Precio = producto.Precio;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = $"Producto con id {id} fue modificado correctamente.", producto = existe });
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflicto de concurrencia al actualizar producto {Id}", id);
                return Conflict(new { error = "El producto fue modificado por otro proceso." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar producto {Id}", id);
                return StatusCode(500, new { error = "Error al actualizar el producto." });
            }
        }

        // DELETE: api/productos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                    return NotFound(new { error = $"No existe un producto con id {id}." });

                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = $"Producto con id {id} fue eliminado correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar producto {Id}", id);
                return StatusCode(500, new { error = "Error al eliminar el producto." });
            }
        }
    }
}
