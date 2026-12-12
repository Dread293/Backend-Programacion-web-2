using Backend.Modules;

namespace backend.Modules;

public class Pago
{
    public int PagoId {get; set;}
    public DateTimeOffset Fecha {get; set;}
    public decimal Monto {get; set;}
    public string Tipo {get; set;}
    public string Metodo {get; set;}
    
    public int PedidoId {get; set;}
    public Pedido Pedido {get; set;}
}
