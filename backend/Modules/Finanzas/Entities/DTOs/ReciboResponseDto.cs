namespace backend.Modules;

public class ReciboResponseDto
{
    public int IdRecibo { get; set; }

    public string? Numero { get; set; }

    public DateTime? FechaEmision { get; set; }

    public string? ArchivoPdf { get; set; }

    public int? IdPago { get; set; }
}