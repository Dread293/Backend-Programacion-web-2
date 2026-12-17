using System.ComponentModel.DataAnnotations;

namespace backend.Modules;

public class DisenoCreateDto
{
    [Range(1, int.MaxValue)] public int? Version { get; set; }
    [StringLength(30)] public string? Estado { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public string? Observaciones { get; set; }
    [Range(1, int.MaxValue)] public int? IdPedido { get; set; }
    [Range(1, int.MaxValue)] public int? IdUsuarioDisenador { get; set; }
}

public class DisenoUpdateDto : DisenoCreateDto { }

public class DisenoResponseDto
{
    public int IdDiseno { get; set; }
    public int? Version { get; set; }
    public string? Estado { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public string? Observaciones { get; set; }
    public int? IdPedido { get; set; }
    public int? IdUsuarioDisenador { get; set; }
    public string? NombreDisenador { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<ArchivoAdjuntoResponseDto> Archivos { get; set; } = new();
}

public class ArchivoAdjuntoResponseDto
{
    public int IdArchivo { get; set; }
    public string? Nombre { get; set; }
    public string? Tipo { get; set; }
    public string? RutaArchivo { get; set; }
    public int? Version { get; set; }
    public DateTime? FechaCarga { get; set; }
    public int? IdPedido { get; set; }
    public int? IdDiseno { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
