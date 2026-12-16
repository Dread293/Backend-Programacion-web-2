namespace backend.Modules;

public class AlertaResponseDto
{
    public int IdAlerta { get; set; }

    public string? Tipo { get; set; }

    public string? NivelUrgencia { get; set; }

    public DateTime? FechaGeneracion { get; set; }

    public string? Estado { get; set; }

    public int? IdPedido { get; set; }
}
