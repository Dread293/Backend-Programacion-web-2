using backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class PagoService
{
    private readonly ApplicationDbContext _context;

    public PagoService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Crear un pago
    public async Task<PagoResponseDto> CrearPagoAsync(PagoCreateDto dto)
    {
        if (dto.IdPedido.HasValue)
        {
            var existePedido = await _context.Set<Pedido>()
                .AnyAsync(p => p.IdPedido == dto.IdPedido.Value);

            if (!existePedido)
                throw new NotFoundException("No se encontro el pedido.");
        }

        var pago = new Pago
        {
            Fecha = dto.Fecha ?? DateTime.UtcNow,
            Monto = dto.Monto,
            Tipo = dto.Tipo,
            Metodo = dto.Metodo,
            IdPedido = dto.IdPedido
        };

        await _context.Set<Pago>().AddAsync(pago);
        await _context.SaveChangesAsync();

        return ConvertirAResponseDto(pago);
    }

    // Obtener todos los pagos
    public async Task<List<PagoResponseDto>> ObtenerPagosAsync()
    {
        var pagos = await _context.Set<Pago>()
            .AsNoTracking()
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();

        return pagos.Select(ConvertirAResponseDto).ToList();
    }

    // Obtener un pago por ID
    public async Task<PagoResponseDto?> ObtenerPagoPorIdAsync(int id)
    {
        var pago = await _context.Set<Pago>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPago == id);

        if (pago == null)
            return null;

        return ConvertirAResponseDto(pago);
    }

    // Actualizar un pago
    public async Task<PagoResponseDto?> ActualizarPagoAsync(
        int id,
        PagoUpdateDto dto)
    {
        var pago = await _context.Set<Pago>()
            .FirstOrDefaultAsync(p => p.IdPago == id);

        if (pago == null)
            return null;

        if (dto.IdPedido.HasValue)
        {
            var existePedido = await _context.Set<Pedido>()
                .AnyAsync(p => p.IdPedido == dto.IdPedido.Value);

            if (!existePedido)
                throw new NotFoundException("No se encontro el pedido.");
        }

        pago.Fecha = dto.Fecha;
        pago.Monto = dto.Monto;
        pago.Tipo = dto.Tipo;
        pago.Metodo = dto.Metodo;
        pago.IdPedido = dto.IdPedido;

        await _context.SaveChangesAsync();

        return ConvertirAResponseDto(pago);
    }

    // Eliminar un pago
    
    public async Task<bool> EliminarPagoAsync(int id)
    {
        var pago = await _context.Set<Pago>()
            .FirstOrDefaultAsync(p => p.IdPago == id);

        if (pago == null)
            return false;

        var tieneRecibo = await _context.Set<ReciboInterno>()
            .AnyAsync(r => r.IdPago == id);

        if (tieneRecibo)
            throw new InvalidOperationException(
                "No se puede eliminar el pago porque tiene un recibo asociado."
            );

        _context.Set<Pago>().Remove(pago);

        await _context.SaveChangesAsync();

        return true;
    }


    // Conversion manual de entidad a DTO
    private static PagoResponseDto ConvertirAResponseDto(Pago pago)
    {
        return new PagoResponseDto
        {
            IdPago = pago.IdPago,
            Fecha = pago.Fecha,
            Monto = pago.Monto,
            Tipo = pago.Tipo,
            Metodo = pago.Metodo,
            IdPedido = pago.IdPedido
        };
    }
}
