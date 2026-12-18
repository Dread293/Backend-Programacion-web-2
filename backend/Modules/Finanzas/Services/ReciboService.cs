
using backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class ReciboService
{
    private readonly ApplicationDbContext _context;

    public ReciboService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ReciboResponseDto> CrearReciboAsync(ReciboCreateDto dto)
    {
        var existePago = await _context.Set<Pago>()
            .AnyAsync(p => p.IdPago == dto.IdPago);

        if (!existePago)
            throw new NotFoundException("No se encontró el pago asociado.");

        var reciboExistente = await _context.Set<ReciboInterno>()
            .AnyAsync(r => r.IdPago == dto.IdPago);

        if (reciboExistente)
            throw new InvalidOperationException(
                "Este pago ya tiene un recibo asociado.");

        var recibo = new ReciboInterno
        {
            Numero = dto.Numero,
            FechaEmision = dto.FechaEmision ?? DateTime.UtcNow,
            ArchivoPdf = dto.ArchivoPdf,
            IdPago = dto.IdPago
        };

        await _context.Set<ReciboInterno>().AddAsync(recibo);
        await _context.SaveChangesAsync();

        return ConvertirAResponseDto(recibo);
    }

    public async Task<List<ReciboResponseDto>> ObtenerRecibosAsync()
    {
        var recibos = await _context.Set<ReciboInterno>()
            .AsNoTracking()
            .OrderByDescending(r => r.FechaEmision)
            .ToListAsync();

        return recibos.Select(ConvertirAResponseDto).ToList();
    }

    public async Task<ReciboResponseDto?> ObtenerReciboPorIdAsync(int id)
    {
        var recibo = await _context.Set<ReciboInterno>()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdRecibo == id);

        return recibo == null ? null : ConvertirAResponseDto(recibo);
    }

    public async Task<ReciboResponseDto?> ActualizarReciboAsync(
        int id,
        ReciboUpdateDto dto)
    {
        var recibo = await _context.Set<ReciboInterno>()
            .FirstOrDefaultAsync(r => r.IdRecibo == id);

        if (recibo == null)
            return null;

        var existePago = await _context.Set<Pago>()
            .AnyAsync(p => p.IdPago == dto.IdPago);

        if (!existePago)
            throw new NotFoundException("No se encontró el pago asociado.");

        var otroRecibo = await _context.Set<ReciboInterno>()
            .AnyAsync(r => r.IdPago == dto.IdPago && r.IdRecibo != id);

        if (otroRecibo)
            throw new InvalidOperationException(
                "El pago seleccionado ya tiene otro recibo asociado.");

        recibo.Numero = dto.Numero;
        recibo.FechaEmision = dto.FechaEmision ?? recibo.FechaEmision;
        recibo.ArchivoPdf = dto.ArchivoPdf;
        recibo.IdPago = dto.IdPago;

        await _context.SaveChangesAsync();

        return ConvertirAResponseDto(recibo);
    }

    public async Task<bool> EliminarReciboAsync(int id)
    {
        var recibo = await _context.Set<ReciboInterno>()
            .FirstOrDefaultAsync(r => r.IdRecibo == id);

        if (recibo == null)
            return false;

        _context.Set<ReciboInterno>().Remove(recibo);
        await _context.SaveChangesAsync();

        return true;
    }

    private static ReciboResponseDto ConvertirAResponseDto(
        ReciboInterno recibo)
    {
        return new ReciboResponseDto
        {
            IdRecibo = recibo.IdRecibo,
            Numero = recibo.Numero,
            FechaEmision = recibo.FechaEmision,
            ArchivoPdf = recibo.ArchivoPdf,
            IdPago = recibo.IdPago
        };
    }
}
