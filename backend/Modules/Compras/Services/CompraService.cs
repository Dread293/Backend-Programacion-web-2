using backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class CompraService
{
    private static readonly string[] EstadosPermitidos = { "En proceso", "Recibida", "Cancelada" };

    private readonly ApplicationDbContext _context;

    public CompraService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CompraResponseDto> CrearCompra(CompraCreateDto compraDto, int usuarioId)
    {
        var numero = await ValidarNumeroLibre(compraDto.Numero, null);

        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(x => x.ProveedorId == compraDto.ProveedorId && x.DeletedAt == null)
            ?? throw new NotFoundException("No se encontró el proveedor");

        if (compraDto.Detalles == null || compraDto.Detalles.Count == 0)
            throw new InvalidOperationException("La compra debe tener al menos un detalle.");

        var detalles = new List<DetalleCompra>();
        decimal total = 0;
        var ahora = DateTimeOffset.UtcNow;

        foreach (var objDetalle in compraDto.Detalles)
        {
            if (objDetalle.Cantidad <= 0)
                throw new InvalidOperationException("La cantidad debe ser mayor que 0.");

            if (objDetalle.PrecioUnitario <= 0)
                throw new InvalidOperationException("El precio unitario debe ser mayor que 0.");

            var material = await _context.Materiales
                .FirstOrDefaultAsync(m => m.IdMaterial == objDetalle.MaterialId && m.DeletedAt == null)
                ?? throw new InvalidOperationException($"No se encontró el material con id {objDetalle.MaterialId}.");

            var subtotal = objDetalle.Cantidad * objDetalle.PrecioUnitario;
            total += subtotal;

            var nuevoDetalle = new DetalleCompra(
                objDetalle.Cantidad,
                objDetalle.PrecioUnitario,
                subtotal,
                material.IdMaterial);

            detalles.Add(nuevoDetalle);

            await UpsertProveedorMaterial(
                proveedor.ProveedorId,
                material.IdMaterial,
                objDetalle.PrecioUnitario,
                ahora);
        }

        var nuevaCompra = new Compra(numero, total, proveedor.ProveedorId, usuarioId, detalles);

        await _context.Compras.AddAsync(nuevaCompra);
        await GuardarCambiosAsync();

        return await ObtenerCompra(nuevaCompra.CompraId);
    }

    public async Task<List<CompraResponseDto>> ObtenerCompras()
    {
        return await _context.Compras
            .Where(x => x.DeletedAt == null)
            .Select(x => new CompraResponseDto(
                CompraId: x.CompraId,
                Numero: x.Numero,
                ProveedorId: x.ProveedorId,
                ProveedorNombre: x.Proveedor.Nombre,
                FechaCompra: x.FechaCompra,
                Estado: x.Estado,
                Total: x.Total,
                Detalles: x.DetallesCompras
                    .Select(d => new DetalleCompraResponseDto(
                        DetalleCompraId: d.DetalleCompraId,
                        MaterialId: d.MaterialId,
                        Material: d.Material.Nombre,
                        Cantidad: d.Cantidad,
                        PrecioUnitario: d.PrecioUnitario,
                        Subtotal: d.Subtotal
                    ))
                    .ToList()
            ))
            .ToListAsync();
    }

    public async Task<CompraResponseDto> ObtenerCompra(int idCompra)
    {
        var compra = await _context.Compras
            .Where(x => x.CompraId == idCompra && x.DeletedAt == null)
            .Select(x => new CompraResponseDto(
                CompraId: x.CompraId,
                Numero: x.Numero,
                ProveedorId: x.ProveedorId,
                ProveedorNombre: x.Proveedor.Nombre,
                FechaCompra: x.FechaCompra,
                Estado: x.Estado,
                Total: x.Total,
                Detalles: x.DetallesCompras
                    .Select(d => new DetalleCompraResponseDto(
                        DetalleCompraId: d.DetalleCompraId,
                        MaterialId: d.MaterialId,
                        Material: d.Material.Nombre,
                        Cantidad: d.Cantidad,
                        PrecioUnitario: d.PrecioUnitario,
                        Subtotal: d.Subtotal
                    ))
                    .ToList()
            ))
            .FirstOrDefaultAsync();

        return compra ?? throw new NotFoundException("No se encontró la compra");
    }

    public async Task<CompraResponseDto> ModificarCompra(int idCompra, CompraModifyDto compraDto)
    {
        var compra = await _context.Compras
            .FirstOrDefaultAsync(x => x.CompraId == idCompra && x.DeletedAt == null);

        if (compra == null)
            throw new NotFoundException("No se encontró la compra");

        if (compraDto.Numero == null &&
            compraDto.Estado == null &&
            compraDto.ProveedorId == null)
        {
            throw new InvalidOperationException("No se enviaron cambios.");
        }

        string? numero = null;
        if (compraDto.Numero != null)
            numero = await ValidarNumeroLibre(compraDto.Numero, idCompra);

        string? estado = null;
        if (compraDto.Estado != null)
            estado = ValidarEstado(compraDto.Estado);

        if (compraDto.ProveedorId.HasValue)
        {
            var nuevoProveedorId = compraDto.ProveedorId.Value;
            var proveedor = await _context.Proveedores
                .FirstOrDefaultAsync(x => x.ProveedorId == nuevoProveedorId && x.DeletedAt == null)
                ?? throw new NotFoundException("No se encontró el proveedor");

            if (nuevoProveedorId != compra.ProveedorId)
            {
                compra.ProveedorId = nuevoProveedorId;

                var detalles = await _context.DetallesCompra
                    .Where(d => d.CompraId == idCompra)
                    .ToListAsync();

                var ahora = DateTimeOffset.UtcNow;
                foreach (var detalle in detalles)
                {
                    await UpsertProveedorMaterial(
                        nuevoProveedorId,
                        detalle.MaterialId,
                        detalle.PrecioUnitario,
                        ahora);
                }
            }
        }

        if (numero != null)
            compra.Numero = numero;

        if (estado != null)
            compra.Estado = estado;

        compra.UpdatedAt = DateTimeOffset.UtcNow;

        await GuardarCambiosAsync();

        return await ObtenerCompra(idCompra);
    }

    public async Task<CompraResponseDto> ModificarDetalleCompra(int idCompra, int idDetalle, DetalleCompraModifyDto detalleDto)
    {
        var detalle = await _context.DetallesCompra
            .Include(d => d.Compra)
            .FirstOrDefaultAsync(d =>
                d.DetalleCompraId == idDetalle &&
                d.CompraId == idCompra &&
                d.Compra.DeletedAt == null);

        if (detalle == null)
            throw new NotFoundException("No se encontró el detalle de compra");

        if (detalleDto.Cantidad == null &&
            detalleDto.MaterialId == null &&
            detalleDto.PrecioUnitario == null)
        {
            throw new InvalidOperationException("No se enviaron cambios.");
        }

        var ahora = DateTimeOffset.UtcNow;
        var actualizarCatalogo = false;

        if (detalleDto.Cantidad.HasValue)
        {
            if (detalleDto.Cantidad.Value <= 0)
                throw new InvalidOperationException("La cantidad debe ser mayor que 0.");

            detalle.Cantidad = detalleDto.Cantidad.Value;
        }

        if (detalleDto.PrecioUnitario.HasValue)
        {
            if (detalleDto.PrecioUnitario.Value <= 0)
                throw new InvalidOperationException("El precio unitario debe ser mayor que 0.");

            if (detalleDto.PrecioUnitario.Value != detalle.PrecioUnitario)
                actualizarCatalogo = true;

            detalle.PrecioUnitario = detalleDto.PrecioUnitario.Value;
        }

        if (detalleDto.MaterialId.HasValue)
        {
            var material = await _context.Materiales
                .FirstOrDefaultAsync(m => m.IdMaterial == detalleDto.MaterialId.Value && m.DeletedAt == null)
                ?? throw new InvalidOperationException($"No se encontró el material con id {detalleDto.MaterialId.Value}.");

            if (material.IdMaterial != detalle.MaterialId)
                actualizarCatalogo = true;

            detalle.MaterialId = material.IdMaterial;
        }

        detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
        detalle.UpdatedAt = ahora;

        detalle.Compra.Total = await _context.DetallesCompra
            .Where(d => d.CompraId == idCompra)
            .SumAsync(d => d.DetalleCompraId == idDetalle ? detalle.Subtotal : d.Subtotal);

        detalle.Compra.UpdatedAt = ahora;

        if (actualizarCatalogo)
        {
            await UpsertProveedorMaterial(
                detalle.Compra.ProveedorId,
                detalle.MaterialId,
                detalle.PrecioUnitario,
                ahora);
        }

        await GuardarCambiosAsync();

        return await ObtenerCompra(idCompra);
    }

    private async Task<string> ValidarNumeroLibre(string? numero, int? ignorarId)
    {
        var limpio = numero?.Trim() ?? "";
        if (limpio.Length == 0)
            throw new InvalidOperationException("El número de compra es obligatorio.");

        var numeroMinuscula = limpio.ToLower();
        var existe = await _context.Compras.AnyAsync(x =>
            x.Numero.ToLower() == numeroMinuscula &&
            (ignorarId == null || x.CompraId != ignorarId.Value));

        if (existe)
            throw new InvalidOperationException("Ya existe una compra con ese número.");

        return limpio;
    }

    private static string ValidarEstado(string estado)
    {
        var limpio = estado.Trim();
        var permitido = EstadosPermitidos
            .FirstOrDefault(e => string.Equals(e, limpio, StringComparison.OrdinalIgnoreCase));

        if (permitido == null)
            throw new InvalidOperationException(
                $"El estado debe ser uno de: {string.Join(", ", EstadosPermitidos)}.");

        return permitido;
    }

    private async Task UpsertProveedorMaterial(
        int proveedorId,
        int materialId,
        decimal precioCompra,
        DateTimeOffset fechaCompra)
    {
        var existente = _context.ProveedorMateriales.Local
            .FirstOrDefault(x => x.ProveedorId == proveedorId && x.MaterialId == materialId);

        if (existente == null)
        {
            existente = await _context.ProveedorMateriales
                .Where(x => x.ProveedorId == proveedorId && x.MaterialId == materialId)
                .OrderByDescending(x => x.FechaCompra)
                .ThenByDescending(x => x.ProveedorMaterialId)
                .FirstOrDefaultAsync();
        }

        if (existente == null)
        {
            var nuevo = new ProveedorMaterial(proveedorId, materialId, precioCompra);
            nuevo.FechaCompra = fechaCompra;
            await _context.ProveedorMateriales.AddAsync(nuevo);
        }
        else
        {
            existente.PrecioCompra = precioCompra;
            existente.FechaCompra = fechaCompra;
            existente.UpdatedAt = fechaCompra;
        }
    }

    private async Task GuardarCambiosAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new InvalidOperationException(
                "No se pudo guardar la compra. Verifique que el número no esté repetido y que los datos sean válidos.");
        }
    }
}
