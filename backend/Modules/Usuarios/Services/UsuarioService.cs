using System.Globalization;
using System.Net.Mail;
using System.Text;
using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

// Detecta qué tabla de cargo corresponde según el nombre del rol
// (ignora mayúsculas, tildes y espacios: "Diseñador" == "disenador").
public static class CargoUsuario
{
    public const string Administrador = "administrador";
    public const string Secretaria = "secretaria";
    public const string Disenador = "disenador";
    public const string PersonalTaller = "personaltaller";

    private static readonly string[] Conocidos = { Administrador, Secretaria, Disenador, PersonalTaller };

    public static string Normalizar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return "";

        var sb = new StringBuilder();
        foreach (var c in texto.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }

    public static string? Detectar(string? rolNombre)
    {
        var n = Normalizar(rolNombre);
        return Conocidos.Contains(n) ? n : null;
    }
    
}

public class UsuarioService
{
    private const int LongitudMinimaContrasena = 8;

    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<Usuario> _hasher;

    public UsuarioService(ApplicationDbContext context, IPasswordHasher<Usuario> hasher)
    {
        _context = context;
        _hasher = hasher;
    }
        public async Task<List<UsuarioResponseDto>> ObtenerUsuarios(int? rolId)
    {
        var consulta = ConsultaBase().AsNoTracking();

        if (rolId.HasValue)
            consulta = consulta.Where(u => u.RolId == rolId.Value);

        var usuarios = await consulta.OrderBy(u => u.Nombre).ToListAsync();
        return usuarios.Select(Mapear).ToList();
    }

    public async Task<UsuarioResponseDto> ObtenerUsuario(int idUsuario)
    {
        var usuario = await ConsultaBase().AsNoTracking()
                          .FirstOrDefaultAsync(u => u.UsuarioId == idUsuario)
                      ?? throw new NotFoundException("No se encontró el usuario");

        return Mapear(usuario);
    }
        public async Task<UsuarioResponseDto> CrearUsuario(UsuarioCreateDto dto)
    {
        var nombre = (dto.Nombre ?? "").Trim();
        if (nombre.Length == 0)
            throw new InvalidOperationException("El nombre es obligatorio.");

        var correo = NormalizarCorreo(dto.Correo);
        ValidarContrasena(dto.Contrasena);
        await ValidarCorreoLibre(correo, null);
        var rol = await ObtenerRolValido(dto.RolId);

        var ahora = DateTimeOffset.UtcNow;
        var usuario = new Usuario
        {
            Nombre = nombre,
            Correo = correo,
            Telefono = dto.Telefono?.Trim(),
            Estado = "Activo",
            Rol = rol,
            CreatedAt = ahora,
            UpdatedAt = ahora
        };
        usuario.Contrasena = _hasher.HashPassword(usuario, dto.Contrasena);

        // Usuario y datos del cargo se guardan juntos en una sola operación.
        CrearCargo(usuario, CargoUsuario.Detectar(rol.Nombre), dto);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return Mapear(usuario);
    }
        public async Task<UsuarioResponseDto> ModificarUsuario(int idUsuario, UsuarioModifyDto dto)
    {
        var usuario = await ConsultaBase().FirstOrDefaultAsync(u => u.UsuarioId == idUsuario)
                      ?? throw new NotFoundException("No se encontró el usuario");

        if (dto.Nombre != null)
        {
            var nombre = dto.Nombre.Trim();
            if (nombre.Length == 0)
                throw new InvalidOperationException("El nombre no puede estar vacío.");
            usuario.Nombre = nombre;
        }

        if (dto.Correo != null)
        {
            var correo = NormalizarCorreo(dto.Correo);
            if (correo != usuario.Correo)
            {
                await ValidarCorreoLibre(correo, idUsuario);
                usuario.Correo = correo;
            }
        }

        if (dto.Telefono != null)
            usuario.Telefono = dto.Telefono.Trim();

        if (dto.Estado != null)
        {
            usuario.Estado = dto.Estado.Trim().ToLowerInvariant() switch
            {
                "activo" => "Activo",
                "inactivo" => "Inactivo",
                _ => throw new InvalidOperationException("El estado debe ser 'Activo' o 'Inactivo'.")
            };
        }

        ActualizarCargo(usuario, dto);

        usuario.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return Mapear(usuario);
    }
        public async Task<UsuarioResponseDto> AsignarRol(int idUsuario, UsuarioAsignarRolDto dto)
    {
        var usuario = await ConsultaBase().FirstOrDefaultAsync(u => u.UsuarioId == idUsuario)
                      ?? throw new NotFoundException("No se encontró el usuario");

        var rol = await ObtenerRolValido(dto.RolId);

        var cargoActual = CargoUsuario.Detectar(usuario.Rol?.Nombre);
        var cargoNuevo = CargoUsuario.Detectar(rol.Nombre);

        if (cargoActual != cargoNuevo)
        {
            // Se borra la fila del cargo anterior y se crea la del nuevo.
            if (usuario.Administrador != null) { _context.Remove(usuario.Administrador); usuario.Administrador = null; }
            if (usuario.Secretaria != null) { _context.Remove(usuario.Secretaria); usuario.Secretaria = null; }
            if (usuario.Disenador != null) { _context.Remove(usuario.Disenador); usuario.Disenador = null; }
            if (usuario.PersonalTaller != null) { _context.Remove(usuario.PersonalTaller); usuario.PersonalTaller = null; }

            CrearCargo(usuario, cargoNuevo, dto);
        }
        else
        {
            ActualizarCargo(usuario, dto);
        }

        usuario.Rol = rol;
        usuario.UpdatedAt = DateTimeOffset.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException(
                "No se pudo cambiar el rol: el usuario tiene registros asociados a su cargo actual (órdenes, diseños, etc.).");
        }

        return Mapear(usuario);
    }
        public async Task EliminarUsuario(int idUsuario, int idUsuarioActual)
    {
        if (idUsuario == idUsuarioActual)
            throw new InvalidOperationException("No puedes eliminar tu propio usuario.");

        var usuario = await _context.Usuarios
                          .FirstOrDefaultAsync(u => u.UsuarioId == idUsuario && u.DeletedAt == null)
                      ?? throw new NotFoundException("No se encontró el usuario");

        var ahora = DateTimeOffset.UtcNow;
        usuario.DeletedAt = ahora;
        usuario.UpdatedAt = ahora;
        usuario.Estado = "Inactivo";

        await _context.SaveChangesAsync();
    }
        public static void ValidarContrasena(string? contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < LongitudMinimaContrasena)
            throw new InvalidOperationException(
                $"La contraseña debe tener al menos {LongitudMinimaContrasena} caracteres.");
    }

    private IQueryable<Usuario> ConsultaBase()
    {
        return _context.Usuarios
            .Include(u => u.Rol)
            .Include(u => u.Administrador)
            .Include(u => u.Secretaria)
            .Include(u => u.Disenador)
            .Include(u => u.PersonalTaller)
            .Where(u => u.DeletedAt == null);
    }
        private static string NormalizarCorreo(string? correo)
    {
        var limpio = (correo ?? "").Trim().ToLowerInvariant();
        if (!MailAddress.TryCreate(limpio, out var direccion) || direccion.Address != limpio)
            throw new InvalidOperationException("El correo no es válido.");
        return limpio;
    }

    private async Task ValidarCorreoLibre(string correo, int? ignorarId)
    {
        var existe = await _context.Usuarios.AnyAsync(u =>
            u.DeletedAt == null &&
            u.Correo != null &&
            u.Correo.ToLower() == correo &&
            (ignorarId == null || u.UsuarioId != ignorarId));

        if (existe)
            throw new InvalidOperationException("Ya existe un usuario con ese correo.");
    }

    private async Task<Rol> ObtenerRolValido(int rolId)
    {
        return await _context.Roles.FirstOrDefaultAsync(r => r.RolId == rolId && r.DeletedAt == null)
               ?? throw new InvalidOperationException("El rol indicado no existe.");
    }
        private static void CrearCargo(Usuario usuario, string? cargo, UsuarioCargoBaseDto d)
    {
        switch (cargo)
        {
            case CargoUsuario.Administrador:
                usuario.Administrador = new Administrador { NivelAcceso = d.NivelAcceso };
                break;
            case CargoUsuario.Secretaria:
                usuario.Secretaria = new Secretaria { ZonaVentas = d.ZonaVentas, MetaMensual = d.MetaMensual };
                break;
            case CargoUsuario.Disenador:
                usuario.Disenador = new Disenador { Especialidad = d.Especialidad, Software = d.Software };
                break;
            case CargoUsuario.PersonalTaller:
                usuario.PersonalTaller = new PersonalTaller { Especialidad = d.Especialidad, Turno = d.Turno };
                break;
        }
    }

    private static void ActualizarCargo(Usuario u, UsuarioCargoBaseDto d)
    {
        if (u.Administrador != null)
            u.Administrador.NivelAcceso = d.NivelAcceso ?? u.Administrador.NivelAcceso;

        if (u.Secretaria != null)
        {
            u.Secretaria.ZonaVentas = d.ZonaVentas ?? u.Secretaria.ZonaVentas;
            u.Secretaria.MetaMensual = d.MetaMensual ?? u.Secretaria.MetaMensual;
        }

        if (u.Disenador != null)
        {
            u.Disenador.Especialidad = d.Especialidad ?? u.Disenador.Especialidad;
            u.Disenador.Software = d.Software ?? u.Disenador.Software;
        }

        if (u.PersonalTaller != null)
        {
            u.PersonalTaller.Especialidad = d.Especialidad ?? u.PersonalTaller.Especialidad;
            u.PersonalTaller.Turno = d.Turno ?? u.PersonalTaller.Turno;
        }
    }
        private static UsuarioResponseDto Mapear(Usuario u)
    {
        UsuarioCargoDto? cargo = null;

        if (u.Administrador != null)
            cargo = new UsuarioCargoDto(NivelAcceso: u.Administrador.NivelAcceso);
        else if (u.Secretaria != null)
            cargo = new UsuarioCargoDto(ZonaVentas: u.Secretaria.ZonaVentas, MetaMensual: u.Secretaria.MetaMensual);
        else if (u.Disenador != null)
            cargo = new UsuarioCargoDto(Especialidad: u.Disenador.Especialidad, Software: u.Disenador.Software);
        else if (u.PersonalTaller != null)
            cargo = new UsuarioCargoDto(Especialidad: u.PersonalTaller.Especialidad, Turno: u.PersonalTaller.Turno);

        return new UsuarioResponseDto(
            u.UsuarioId,
            u.Nombre,
            u.Correo,
            u.Telefono,
            u.Estado,
            u.RolId,
            u.Rol?.Nombre,
            u.UltimoAcceso,
            u.CreatedAt,
            cargo);
    }
}