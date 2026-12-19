using backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;
[Authorize(Roles = "Administrador,Secretaria")]
[Route("api/[controller]")]
[ApiController]
public class ProformaController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProformaController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<ProformaResponseDto>> CrearProforma(ProformaCreateDto dto)
    {
        if (!await _context.Pedidos.AnyAsync(p => p.IdPedido == dto.IdPedido))
            return BadRequest(new { mensaje = "El pedido indicado no existe." });

        var numero = string.IsNullOrWhiteSpace(dto.Numero)
            ? $"PRO-{dto.IdPedido}-{DateTime.UtcNow:yyyyMMddHHmmss}"
            : dto.Numero.Trim();

        if (await _context.Proformas.AnyAsync(p => p.Numero == numero))
            return Conflict(new { mensaje = "Ya existe una proforma con ese número." });

        var proforma = new Proforma
        {
            Numero = numero,
            FechaEmision = dto.FechaEmision ?? DateTime.UtcNow,
            ValidezDias = dto.ValidezDias,
            ArchivoPdf = Limpiar(dto.ArchivoPdf),
            Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Emitida" : dto.Estado.Trim(),
            IdPedido = dto.IdPedido,
            CreatedAt = DateTime.UtcNow
        };

        _context.Proformas.Add(proforma);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerProformaPorId),
            new { idProforma = proforma.IdProforma }, Mapear(proforma));
    }

    [HttpGet]
    public async Task<ActionResult<List<ProformaResponseDto>>> ObtenerProformas()
    {
        var lista = await _context.Proformas.AsNoTracking()
            .OrderByDescending(p => p.FechaEmision)
            .ToListAsync();

        return Ok(lista.Select(Mapear).ToList());
    }

    [HttpGet("{idProforma:int}")]
    public async Task<ActionResult<ProformaResponseDto>> ObtenerProformaPorId(int idProforma)
    {
        var proforma = await _context.Proformas.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdProforma == idProforma);

        if (proforma == null)
            return NotFound(new { mensaje = "No se encontró la proforma." });

        return Ok(Mapear(proforma));
    }

    [HttpGet("pedido/{idPedido:int}")]
    public async Task<ActionResult<List<ProformaResponseDto>>> ObtenerPorPedido(int idPedido)
    {
        if (!await _context.Pedidos.AnyAsync(p => p.IdPedido == idPedido))
            return NotFound(new { mensaje = "No se encontró el pedido." });

        var lista = await _context.Proformas.AsNoTracking()
            .Where(p => p.IdPedido == idPedido)
            .OrderByDescending(p => p.FechaEmision)
            .ToListAsync();

        return Ok(lista.Select(Mapear).ToList());
    }

    [HttpPatch("{idProforma:int}")]
    public async Task<ActionResult<ProformaResponseDto>> ModificarProforma(
        int idProforma, ProformaModifyDto dto)
    {
        var proforma = await _context.Proformas
            .FirstOrDefaultAsync(p => p.IdProforma == idProforma);

        if (proforma == null)
            return NotFound(new { mensaje = "No se encontró la proforma." });

        var nuevoNumero = dto.Numero == null ? proforma.Numero : Limpiar(dto.Numero);
        if (nuevoNumero != null && await _context.Proformas.AnyAsync(
            p => p.IdProforma != idProforma && p.Numero == nuevoNumero))
            return Conflict(new { mensaje = "Ya existe otra proforma con ese número." });

        proforma.Numero = nuevoNumero;
        proforma.FechaEmision = dto.FechaEmision ?? proforma.FechaEmision;
        proforma.ValidezDias = dto.ValidezDias ?? proforma.ValidezDias;
        proforma.ArchivoPdf = dto.ArchivoPdf == null ? proforma.ArchivoPdf : Limpiar(dto.ArchivoPdf);
        proforma.Estado = dto.Estado == null ? proforma.Estado : Limpiar(dto.Estado);
        proforma.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(Mapear(proforma));
    }

    private static ProformaResponseDto Mapear(Proforma p) => new(
        p.IdProforma, p.Numero, p.FechaEmision, p.ValidezDias,
        p.ArchivoPdf, p.Estado, p.IdPedido
    );

    private static string? Limpiar(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
