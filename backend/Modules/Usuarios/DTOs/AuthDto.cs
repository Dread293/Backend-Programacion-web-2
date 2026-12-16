namespace backend.Modules.Autenticacion;

public class LoginDto
{
    public string Correo { get; set; } = null!;
    public string Contrasena { get; set; } = null!;
}

public class CambiarContrasenaDto
{
    // Obligatoria, salvo que el usuario aún no tenga contraseña (entró solo con Google/GitHub/Discord).
    public string? ContrasenaActual { get; set; }
    public string ContrasenaNueva { get; set; } = null!;
}

public record UsuarioSesionDto(int UsuarioId, string? Nombre, string? Correo, string? Rol);

public record LoginResponseDto(string Token, UsuarioSesionDto Usuario);

