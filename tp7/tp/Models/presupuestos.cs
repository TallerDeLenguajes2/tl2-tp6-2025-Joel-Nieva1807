using EspacioPresupuestoDetalle;

namespace EspacioPresupuestos;

public class Presupuestos
{
    public int IdPresupuesto {get; set;}
    public string nombreDestinatario {get; set;}
    public DateTime FechaCreacion {get; set;}
    public List<PresupuestoDetalle> detalle { get; set; }

    public int MontoPresupuesto()
    {
        return 0;
    }

    public float MontoPresupuestoConIva()//considerar iva 21
    {
        return 0;
    }
    
    public int CantidadProductos() //contar total de productos (sumador de todas las cantidades del detalle)
    {
        return 0;
    }
}