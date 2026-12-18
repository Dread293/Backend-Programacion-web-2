namespace backend.Modules;

public class PagoResponseDto
{
    public int IdPago { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? Monto { get; set; }

    public string? Tipo { get; set; }

    public string? Metodo { get; set; }

    public int? IdPedido { get; set; }
}