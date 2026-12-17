namespace backend.Modules;

public class RolCreateDto
{
    public string Nombre { get; set; } = null!;
}

public class RolModifyDto
{
    public string? Nombre { get; set; }
}

public record RolResponseDto(
    int RolId,
    string Nombre,
    int TotalUsuarios,
    DateTimeOffset CreatedAt
);