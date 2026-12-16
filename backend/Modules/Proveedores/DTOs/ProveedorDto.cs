namespace backend.Modules;

public class ProveedorCreateDto
{
    public string Nombre { get; set; }
    public string TipoInsumo { get; set; }//()
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
}

public class ProveedorModifyDto
{
    public string? Nombre { get; set; }
    public string? TipoInsumo { get; set; }//()
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
}

public record ProveedorResponseDto
(
    string Nombre,
    string TipoInsumo,//()
    string? Telefono,
    string? Correo,
    string Estado,//()
    DateTimeOffset CreatedAt
);
