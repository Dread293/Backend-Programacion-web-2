using backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class RolService
{
    private readonly ApplicationDbContext _context;

    public RolService(ApplicationDbContext context)
    {
        _context = context;
    }
        public async Task<List<RolResponseDto>> ObtenerRoles()
    {
        return await _context.Roles
            .AsNoTracking()
            .Where(r => r.DeletedAt == null)
            .OrderBy(r => r.Nombre)
            .Select(r => new RolResponseDto(
                r.RolId,
                r.Nombre,
                r.Usuarios.Count(u => u.DeletedAt == null),
                r.CreatedAt))
            .ToListAsync();
    }

    public async Task<RolResponseDto> ObtenerRol(int idRol)
    {
        var rol = await _context.Roles
            .AsNoTracking()
            .Where(r => r.RolId == idRol && r.DeletedAt == null)
            .Select(r => new RolResponseDto(
                r.RolId,
                r.Nombre,
                r.Usuarios.Count(u => u.DeletedAt == null),
                r.CreatedAt))
            .FirstOrDefaultAsync();

        return rol ?? throw new NotFoundException("No se encontró el rol");
    }
        public async Task<RolResponseDto> CrearRol(RolCreateDto dto)
    {
        var nombre = ValidarNombre(dto.Nombre);
        await ValidarNombreLibre(nombre, null);

        var ahora = DateTimeOffset.UtcNow;
        var rol = new Rol { Nombre = nombre, CreatedAt = ahora, UpdatedAt = ahora };

        _context.Roles.Add(rol);
        await _context.SaveChangesAsync();

        return new RolResponseDto(rol.RolId, rol.Nombre, 0, rol.CreatedAt);
    }
        public async Task<RolResponseDto> ModificarRol(int idRol, RolModifyDto dto)
    {
        var rol = await _context.Roles.FirstOrDefaultAsync(r => r.RolId == idRol && r.DeletedAt == null)
                  ?? throw new NotFoundException("No se encontró el rol");

        if (dto.Nombre != null)
        {
            ProtegerRolBase(rol, "renombrar");

            var nombre = ValidarNombre(dto.Nombre);
            await ValidarNombreLibre(nombre, idRol);
            rol.Nombre = nombre;
        }

        rol.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return await ObtenerRol(idRol);
    }
        public async Task EliminarRol(int idRol)
    {
        var rol = await _context.Roles.FirstOrDefaultAsync(r => r.RolId == idRol && r.DeletedAt == null)
                  ?? throw new NotFoundException("No se encontró el rol");

        ProtegerRolBase(rol, "eliminar");

        var usuarios = await _context.Usuarios.CountAsync(u => u.RolId == idRol && u.DeletedAt == null);
        if (usuarios > 0)
            throw new InvalidOperationException(
                $"No se puede eliminar el rol: tiene {usuarios} usuario(s) asignado(s).");

        rol.DeletedAt = DateTimeOffset.UtcNow;
        rol.UpdatedAt = rol.DeletedAt.Value;
        await _context.SaveChangesAsync();
    }
     private static void ProtegerRolBase(Rol rol, string accion)
    {
        if (CargoUsuario.Detectar(rol.Nombre) != null)
            throw new InvalidOperationException(
                $"No se puede {accion} el rol base '{rol.Nombre}': el sistema depende de él.");
    }

    private static string ValidarNombre(string? nombre)
    {
        var limpio = (nombre ?? "").Trim();
        if (limpio.Length == 0)
            throw new InvalidOperationException("El nombre del rol es obligatorio.");
        return limpio;
    }

    private async Task ValidarNombreLibre(string nombre, int? ignorarId)
    {
        var minus = nombre.ToLower();
        var existe = await _context.Roles.AnyAsync(r =>
            r.DeletedAt == null &&
            r.Nombre.ToLower() == minus &&
            (ignorarId == null || r.RolId != ignorarId));

        if (existe)
            throw new InvalidOperationException("Ya existe un rol con ese nombre.");
    }
}