namespace backend.Modules;

public class Pago
{
    public int IdPago { get; set; }
    public DateTime? Fecha { get; set; }
    public decimal? Monto { get; set; }
    public string? Tipo { get; set; }
    public string? Metodo { get; set; }
    public int? IdPedido { get; set; }

    // N a 1 (opcional): muchos pagos -> un pedido
    public Pedido? Pedido { get; set; }

    // 1 a 1: un pago <-> un recibo interno (la llave foránea está en ReciboInterno)
    public ReciboInterno? Recibo { get; set; }
}