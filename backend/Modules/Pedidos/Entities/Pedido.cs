namespace backend.Modules;

public class Pedido
{
    public int PedidoId {get; set;}
    public string Codigo {get; set;}
    public DateTimeOffset FechaPedido {get; set;}
    public DateTimeOffset FechaEntrega {get; set;}
    //public string Estado {get; set;}
    public string Prioridad {get; set;}
    public decimal Total {get; set;}
    public decimal Saldo {get; set;}
    public int DiasRestantes {get; set;}
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public int ClienteId {get; set;}
    public Cliente Cliente {get; set;}
    public int SecretariaId {get; set;}
    public Secretaria Secretaria {get; set;}

}
