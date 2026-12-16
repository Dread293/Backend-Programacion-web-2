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

    public async Task<int> CrearProveedor(ProveedorCreateDto proveedorDto)
    {
        var nuevoProveedor = new Proveedor(
            proveedorDto.Nombre,
            proveedorDto.TipoInsumo,
            proveedorDto.Telefono,
            proveedorDto.Correo
        );

        await _context.Proveedores.AddAsync(nuevoProveedor);
        await _context.SaveChangesAsync();

        return nuevoProveedor.ProveedorId;
    }

    public async Task<List<ProveedorResponseDto>> ObtenerProveedor()
    {
        return await _context.Proveedores
            .Where(x => x.Estado == "Activo" && x.DeletedAt == null)
            .Select(x => new ProveedorResponseDto(
                Nombre: x.Nombre,
                TipoInsumo: x.TipoInsumo,
                Telefono: x.Telefono,
                Correo: x.Correo,
                Estado: x.Estado,
                CreatedAt: x.CreatedAt
            ))
            .ToListAsync();
    }

    public async Task ModificarProveedor(int idProveedor, ProveedorModifyDto proveedorDto)
    {
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(x => x.ProveedorId == idProveedor);

        if (proveedor == null)
            throw new NotFoundException("No se encontro el proveedor");

        proveedor.Nombre = proveedorDto.Nombre ?? proveedor.Nombre;
        proveedor.Telefono = proveedorDto.Telefono ?? proveedor.Telefono;
        proveedor.TipoInsumo = proveedorDto.TipoInsumo ?? proveedor.TipoInsumo;
        proveedor.Correo = proveedorDto.Correo ?? proveedor.Correo;
        proveedor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }
}