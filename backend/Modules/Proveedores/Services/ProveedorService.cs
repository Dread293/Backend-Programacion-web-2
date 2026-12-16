using System.Net.Mail;
using backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class ProveedorService
{
    private readonly ApplicationDbContext _context;

    public ProveedorService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProveedorResponseDto> CrearProveedor(ProveedorCreateDto proveedorDto)
    {
        var nombre = ValidarTextoObligatorio(proveedorDto.Nombre, "El nombre");
        var tipoInsumo = ValidarTextoObligatorio(proveedorDto.TipoInsumo, "El tipo de insumo");
        var telefono = ValidarTelefono(proveedorDto.Telefono);
        var correo = ValidarCorreo(proveedorDto.Correo);

        await ValidarProveedorLibre(nombre, correo, null);

        var nuevoProveedor = new Proveedor(
            nombre,
            tipoInsumo,
            telefono,
            correo
        );

        await _context.Proveedores.AddAsync(nuevoProveedor);
        await _context.SaveChangesAsync();

        return Mapear(nuevoProveedor);
    }

    public async Task<List<ProveedorResponseDto>> ObtenerProveedor()
    {
        return await _context.Proveedores
            .AsNoTracking()
            .Where(x => x.DeletedAt == null)
            .OrderBy(x => x.Nombre)
            .Select(x => new ProveedorResponseDto(
                ProveedorId: x.ProveedorId,
                Nombre: x.Nombre,
                TipoInsumo: x.TipoInsumo,
                Telefono: x.Telefono,
                Correo: x.Correo,
                Estado: x.Estado,
                CreatedAt: x.CreatedAt
            ))
            .ToListAsync();
    }

    public async Task<ProveedorResponseDto> ObtenerProveedorPorId(int idProveedor)
    {
        var proveedor = await _context.Proveedores
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProveedorId == idProveedor && x.DeletedAt == null)
            ?? throw new NotFoundException("No se encontró el proveedor");

        return Mapear(proveedor);
    }
//
    public async Task<ProveedorResponseDto> ModificarProveedor(int idProveedor, ProveedorModifyDto proveedorDto)
    {
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(x => x.ProveedorId == idProveedor && x.DeletedAt == null);

        if (proveedor == null)
            throw new NotFoundException("No se encontró el proveedor");

        if (proveedorDto.Nombre == null &&
            proveedorDto.TipoInsumo == null &&
            proveedorDto.Telefono == null &&
            proveedorDto.Correo == null)
        {
            throw new InvalidOperationException("No se enviaron cambios.");
        }

        string? nombre = null;
        string? tipoInsumo = null;
        string? telefono = null;
        string? correo = null;

        if (proveedorDto.Nombre != null)
            nombre = ValidarTextoObligatorio(proveedorDto.Nombre, "El nombre");

        if (proveedorDto.TipoInsumo != null)
            tipoInsumo = ValidarTextoObligatorio(proveedorDto.TipoInsumo, "El tipo de insumo");

        if (proveedorDto.Telefono != null)
            telefono = ValidarTelefono(proveedorDto.Telefono);

        if (proveedorDto.Correo != null)
            correo = ValidarCorreo(proveedorDto.Correo);

        if (nombre != null || correo != null)
            await ValidarProveedorLibre(nombre, correo, idProveedor);

        if (nombre != null)
            proveedor.Nombre = nombre;

        if (tipoInsumo != null)
            proveedor.TipoInsumo = tipoInsumo;

        if (telefono != null)
            proveedor.Telefono = telefono;

        if (correo != null)
            proveedor.Correo = correo;

        proveedor.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return Mapear(proveedor);
    }

    public async Task EliminarProveedor(int idProveedor)
    {
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(x => x.ProveedorId == idProveedor && x.DeletedAt == null)
            ?? throw new NotFoundException("No se encontró el proveedor");

        var ahora = DateTimeOffset.UtcNow;
        proveedor.DeletedAt = ahora;
        proveedor.UpdatedAt = ahora;
        proveedor.Estado = "Inactivo";

        await _context.SaveChangesAsync();
    }

    public async Task<List<ProveedorMaterialResponseDto>> ObtenerMaterialesProveedor(int idProveedor)
    {
        var existeProveedor = await _context.Proveedores
            .AsNoTracking()
            .AnyAsync(x => x.ProveedorId == idProveedor && x.DeletedAt == null);

        if (!existeProveedor)
            throw new NotFoundException("No se encontró el proveedor");

        return await _context.ProveedorMateriales
            .AsNoTracking()
            .Where(x => x.ProveedorId == idProveedor)
            .OrderBy(x => x.Material.Nombre)
            .Select(x => new ProveedorMaterialResponseDto(
                ProveedorMaterialId: x.ProveedorMaterialId,
                MaterialId: x.MaterialId,
                NombreMaterial: x.Material.Nombre,
                PrecioCompra: x.PrecioCompra,
                FechaCompra: x.FechaCompra
            ))
            .ToListAsync();
    }

    private static ProveedorResponseDto Mapear(Proveedor proveedor)
    {
        return new ProveedorResponseDto(
            ProveedorId: proveedor.ProveedorId,
            Nombre: proveedor.Nombre,
            TipoInsumo: proveedor.TipoInsumo,
            Telefono: proveedor.Telefono,
            Correo: proveedor.Correo,
            Estado: proveedor.Estado,
            CreatedAt: proveedor.CreatedAt
        );
    }

    private static string ValidarTextoObligatorio(string? valor, string campo)
    {
        var limpio = valor?.Trim() ?? "";
        if (limpio.Length == 0)
            throw new InvalidOperationException($"{campo} es obligatorio.");

        return limpio;
    }

    private static string? ValidarTelefono(string? telefono)
    {
        if (telefono == null)
            return null;

        var limpio = telefono.Trim();
        if (limpio.Length == 0)
            throw new InvalidOperationException("El teléfono no puede estar vacío.");

        return limpio;
    }

    private static string? ValidarCorreo(string? correo)
    {
        if (correo == null)
            return null;

        var limpio = correo.Trim().ToLowerInvariant();
        if (!MailAddress.TryCreate(limpio, out var direccion) || direccion.Address != limpio)
            throw new InvalidOperationException("El correo no es válido.");

        return limpio;
    }

    private async Task ValidarProveedorLibre(string? nombre, string? correo, int? ignorarId)
    {
        if (nombre != null)
        {
            var nombreMinuscula = nombre.ToLower();
            var existeNombre = await _context.Proveedores.AnyAsync(x =>
                x.DeletedAt == null &&
                x.Nombre.ToLower() == nombreMinuscula &&
                (ignorarId == null || x.ProveedorId != ignorarId.Value));

            if (existeNombre)
                throw new InvalidOperationException("Ya existe un proveedor con ese nombre.");
        }

        if (correo != null)
        {
            var existeCorreo = await _context.Proveedores.AnyAsync(x =>
                x.DeletedAt == null &&
                x.Correo != null &&
                x.Correo.ToLower() == correo &&
                (ignorarId == null || x.ProveedorId != ignorarId.Value));

            if (existeCorreo)
                throw new InvalidOperationException("Ya existe un proveedor con ese correo.");
        }
    }
}
