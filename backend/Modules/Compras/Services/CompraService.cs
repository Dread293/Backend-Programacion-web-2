using backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class CompraService
{
    private readonly ApplicationDbContext _context;

    public CompraService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CrearCompra(CompraCreateDto compraDto, int usuarioId)
    {
        //validaciones


        var proveedor = await _context.Proveedores.FirstOrDefaultAsync(x => x.ProveedorId == compraDto.ProveedorId);
        if (proveedor == null) throw new NotFoundException("No se encontro al proveedor");


        decimal total = 0;
        decimal subtotal = 0;
        ICollection<DetalleCompra> detalles = new List<DetalleCompra>();

        foreach (var objDetalle in compraDto.Detalles)
        {

            //var material = await _context.Material.Then(x => x.ProveedorMaterial).FirstOrDefaultAsync(x => x.MaterialId == objDetalle.MaterialId);
            //if (material == null) return NotFound("No se encontro el material");

            if (objDetalle.Cantidad <= 0) throw new Exception("La cantidad no puede ser menor o igual a 0");

            //subtotal = material.ProveedorMaterial.precioCompra*objDetalle.Cantidad;
            total += subtotal;

            //var nuevoDetalle = new DetalleCompra(objDetalle.Cantidad, material.ProveedorMaterial.precioCompra, subtotal, material.MaterialId);}

            //detalles.Add(nuevoDetalle);
        }

        var nuevaCompra = new Compra(compraDto.Numero, total, proveedor.ProveedorId, usuarioId, detalles);

        await _context.Compras.AddAsync(nuevaCompra);
        await _context.SaveChangesAsync();
    }

    public async Task<List<CompraResponseDto>> ObtenerCompras()
    {

        var compras = await _context.Compras
            .Where(x => x.DeletedAt == null)
            .Select(x => new CompraResponseDto
            (
                Numero: x.Numero,
                FechaCompra: x.FechaCompra,
                Estado: x.Estado,
                Total: x.Total,
                Detalles: x.DetallesCompras
                    .Select(d => new DetalleCompraResponseDto(
                        Cantidad: d.Cantidad,
                        PrecioUnitario: d.PrecioUnitario,
                        Subtotal: d.Subtotal,
                        Material: "kkk"
                    ))
                    .ToList()
            ))
            .ToListAsync();

        return compras;
    }

    public async Task ModificarCompra(int idCompra, CompraModifyDto compraDto)
    {
        var compra = await _context.Compras
            .FirstOrDefaultAsync(x => x.CompraId == idCompra && x.DeletedAt == null);

        if (compra == null)
            throw new NotFoundException("No se encontro la compra");

        if (compraDto.ProveedorId.HasValue)
        {
            var existeProveedor = await _context.Proveedores
                .AnyAsync(x => x.ProveedorId == compraDto.ProveedorId.Value);

            if (!existeProveedor)
                throw new NotFoundException("No se encontro el proveedor");

            compra.ProveedorId = compraDto.ProveedorId.Value;
        }

        compra.Numero = compraDto.Numero ?? compra.Numero;
        compra.Estado = compraDto.Estado ?? compra.Estado;
        compra.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

    }

    public async Task ModificarDetalleCompra(int idCompra, int idDetalle, DetalleCompraModifyDto detalleDto)
    {
        var detalle = await _context.DetallesCompra
            .Include(d => d.Compra)
            .FirstOrDefaultAsync(d =>
                d.DetalleCompraId == idDetalle &&
                d.CompraId == idCompra &&
                d.Compra.DeletedAt == null);

        if (detalle == null)
            throw new NotFoundException("No se encontro el detalle de compra");

        if (detalleDto.Cantidad.HasValue)
        {
            if (detalleDto.Cantidad.Value <= 0)
                throw new Exception("La cantidad debe ser mayor que 0");

            detalle.Cantidad = detalleDto.Cantidad.Value;
        }

        if (detalleDto.MaterialId.HasValue)
        {

            //var material = await _context.Material.Then(x => x.ProveedorMaterial).FirstOrDefaultAsync(x => x.MaterialId == objDetalle.MaterialId);
            //if (material == null) return NotFound("No se encontro el material");

            //detalle.MaterialId = material.MaterialId;
        }

        detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
        detalle.UpdatedAt = DateTimeOffset.UtcNow;

        detalle.Compra.Total = await _context.DetallesCompra
            .Where(d => d.CompraId == idCompra)
            .SumAsync(d => d.DetalleCompraId == idDetalle ? detalle.Subtotal : d.Subtotal);

        detalle.Compra.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
    }
}

