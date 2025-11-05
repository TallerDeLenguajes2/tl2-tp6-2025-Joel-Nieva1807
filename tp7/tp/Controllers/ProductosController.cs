using EspacioProductos;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private ProductoRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }
    //A partir de aquí van todos los Action Methods (Get, Post,etc.)

    [HttpPost]// Ejemplo de cómo dar de alta un producto 
    public ActionResult<string> AltaProducto([FromBody] Productos nuevoProducto)
    {
        if (nuevoProducto == null) return BadRequest("El pedido no puede ser nulo"); //404, si el body es inválido o nulo
        productoRepository.Create(nuevoProducto);
        return Ok("Producto dado de alta exitosamente");
    }

    [HttpPut("{id}")]
    public ActionResult<string> ModificarNombreProducto(int id, [FromBody] Productos producto) //ver
    {
        if (producto == null) return BadRequest("El pedido no puede ser nulo"); //404, si el body es inválido o nulo
        if (id <= 0) return BadRequest("id invalido"); //404, si el id es inválido o nulo
        productoRepository.Update(id, producto);
        return Ok("Se modifico el nombre de el producto exitosamente");   
    }

    //Ejemplo de cómo listar los productos
    [HttpGet]
    public ActionResult<List<Productos>> GetProductos()
    {
        List<Productos> listaProductos;
        listaProductos = productoRepository.Getall();
        return Ok(listaProductos);
    }

    [HttpGet("{id}")]
    public ActionResult<Productos> GetProductoPorId(int id)
    {
        Productos producto = new Productos();
        producto = productoRepository.GetByld(id);
        return Ok(producto);
    }
    //Ejemplo de cómo eliminar un producto
    [HttpDelete("{id}")]
    public ActionResult DeleteProducto(int id)
    {
        bool eliminado = productoRepository.Delete(id);
        if (eliminado)
        {
            return NoContent();// HTTP 204 (Eliminación exitosa)
        }
        else
        {
            return NotFound($"No se encontró el producto con ID {id} para eliminar.");
        }
    }
}