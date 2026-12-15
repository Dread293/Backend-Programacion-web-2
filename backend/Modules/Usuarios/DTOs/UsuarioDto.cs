namespace backend.Modules;

// Datos propios del cargo. Solo se usan los que correspondan al rol del usuario:
//   Administrador  -> NivelAcceso
//   Secretaria     -> ZonaVentas, MetaMensual
//   Disenador      -> Especialidad, Software
//   PersonalTaller -> Especialidad, Turno
public abstract class UsuarioCargoBaseDto
{
    public string? NivelAcceso { get; set; }
    public string? ZonaVentas { get; set; }
    public decimal? MetaMensual { get; set; }
    public string? Especialidad { get; set; }
    public string? Software { get; set; }
    public string? Turno { get; set; }
}

public class UsuarioCreateDto : UsuarioCargoBaseDto
{
    public string Nombre { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string? Telefono { get; set; }
    public string Contrasena { get; set; } = null!;
    public int RolId { get; set; }
}

public class UsuarioModifyDto : UsuarioCargoBaseDto
{
    public string? Nombre { get; set; }
    public string? Correo { get; set; }
    public string? Telefono { get; set; }
    public string? Estado { get; set; }   // "Activo" | "Inactivo"
}

public class UsuarioAsignarRolDto : UsuarioCargoBaseDto
{
    public int RolId { get; set; }
}
public record UsuarioCargoDto(
    string? NivelAcceso = null,
    string? ZonaVentas = null,
    decimal? MetaMensual = null,
    string? Especialidad = null,
    string? Software = null,
    string? Turno = null
);

// Nunca incluye la contraseña.
public record UsuarioResponseDto(
    int UsuarioId,
    string? Nombre,
    string? Correo,
    string? Telefono,
    string? Estado,
    int? RolId,
    string? Rol,
    DateTimeOffset? UltimoAcceso,
    DateTimeOffset CreatedAt,
    UsuarioCargoDto? Cargo
);