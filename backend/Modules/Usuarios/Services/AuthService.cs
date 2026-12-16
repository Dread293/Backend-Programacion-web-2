using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules.Autenticacion;

public class AuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly JwtTokenService _jwt;

    public AuthService(ApplicationDbContext context, IPasswordHasher<Usuario> hasher, JwtTokenService jwt)
    {
        _context = context;
        _hasher = hasher;
        _jwt = jwt;
    }
        public async Task<LoginResponseDto> Login(LoginDto dto)
    {
        var correo = (dto.Correo ?? "").Trim().ToLowerInvariant();
        if (correo.Length == 0 || string.IsNullOrEmpty(dto.Contrasena))
            throw new InvalidOperationException("El correo y la contraseña son obligatorios.");

        var usuario = await _context.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Correo != null && u.Correo.ToLower() == correo && u.DeletedAt == null);

        // Mismo mensaje para "no existe", "sin contraseña" y "contraseña incorrecta",
        // para no revelar qué correos están registrados.
        const string credencialesInvalidas = "Correo o contraseña incorrectos.";

        if (usuario is null || string.IsNullOrEmpty(usuario.Contrasena))
            throw new UnauthorizedAccessException(credencialesInvalidas);

        var resultado = _hasher.VerifyHashedPassword(usuario, usuario.Contrasena, dto.Contrasena);
        if (resultado == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException(credencialesInvalidas);

        if (string.Equals(usuario.Estado, "Inactivo", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("El usuario está inactivo.");

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            usuario.Contrasena = _hasher.HashPassword(usuario, dto.Contrasena);

        usuario.UltimoAcceso = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return new LoginResponseDto(
            _jwt.Generar(usuario),
            new UsuarioSesionDto(usuario.UsuarioId, usuario.Nombre, usuario.Correo, usuario.Rol?.Nombre));
    }
        public async Task CambiarContrasena(int idUsuario, CambiarContrasenaDto dto)
    {
        UsuarioService.ValidarContrasena(dto.ContrasenaNueva);

        var usuario = await _context.Usuarios
                          .FirstOrDefaultAsync(u => u.UsuarioId == idUsuario && u.DeletedAt == null)
                      ?? throw new NotFoundException("No se encontró el usuario");

        if (!string.IsNullOrEmpty(usuario.Contrasena))
        {
            if (string.IsNullOrEmpty(dto.ContrasenaActual))
                throw new InvalidOperationException("Debes indicar tu contraseña actual.");

            var resultado = _hasher.VerifyHashedPassword(usuario, usuario.Contrasena, dto.ContrasenaActual);
            if (resultado == PasswordVerificationResult.Failed)
                throw new InvalidOperationException("La contraseña actual es incorrecta.");

            if (dto.ContrasenaActual == dto.ContrasenaNueva)
                throw new InvalidOperationException("La contraseña nueva debe ser distinta de la actual.");
        }

        usuario.Contrasena = _hasher.HashPassword(usuario, dto.ContrasenaNueva);
        usuario.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
    }
}