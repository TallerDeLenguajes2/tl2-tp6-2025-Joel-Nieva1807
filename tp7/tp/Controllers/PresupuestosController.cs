
using EspacioPresupuestoDetalle;
using Microsoft.AspNetCore.Mvc;
using EspacioPresupuestos;

[ApiController]
[Route("api/[controller]")]
public class PresupuestosController : ControllerBase
{
    private PresupuestoRepository presupuestoRepository;

    public PresupuestosController()
    {
        presupuestoRepository = new PresupuestoRepository();
    }

    // POST /api/Presupuesto
    [HttpPost]
    public ActionResult CrearPresupuesto([FromBody] Presupuestos nuevoPresupuesto)
    {
        if (nuevoPresupuesto == null)
            return BadRequest("El presupuesto no puede ser nulo");

        presupuestoRepository.Create(nuevoPresupuesto);
        return Ok("Presupuesto creado correctamente");
    }

    // POST /api/Presupuesto/{id}/ProductoDetalle
    [HttpPost("{id}/ProductoDetalle")]
    public ActionResult AgregarProductoAPresupuesto(int id, [FromBody] PresupuestoDetalle detalle)
    {
        if (detalle == null || detalle.producto == null)
            return BadRequest("El detalle o el producto no pueden ser nulos");

        presupuestoRepository.Update(id, detalle.producto.idProducto, detalle.cantidad);
        return Ok("Producto agregado al presupuesto correctamente");
    }

    // GET /api/Presupuesto/{id}
    [HttpGet("{id}")]
    public ActionResult<Presupuestos> ObtenerPresupuestoPorId(int id)
    {
        var presupuesto = presupuestoRepository.GetByld(id);
        if (presupuesto == null)
            return NotFound($"No se encontró el presupuesto con ID {id}");
        return Ok(presupuesto);
    }

    // GET /api/Presupuesto
    [HttpGet]
    public ActionResult<List<Presupuestos>> ListarPresupuestos()
    {
        var lista = presupuestoRepository.Getall();
        return Ok(lista);
    }

    // DELETE /api/Presupuesto/{id}
    [HttpDelete("{id}")]
    public ActionResult EliminarPresupuesto(int id)
    {
        bool eliminado = presupuestoRepository.Delete(id);
        if (eliminado)
            return NoContent(); // HTTP 204
        else
            return NotFound($"No se encontró el presupuesto con ID {id} para eliminar.");
    }
}
