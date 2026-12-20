
using backend.Infrastructure.Data;
using backend.Infrastructure.WebSockets;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class AlertaService
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<NotificacionHub> _hubContext;

    public AlertaService(
        ApplicationDbContext context,
        IHubContext<NotificacionHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    // Crear una alerta
    public async Task<AlertaResponseDto> CrearAlertaAsync(
        AlertaCreateDto dto)
    {
        var alerta = new Alerta
        {
            Tipo = dto.Tipo,
            NivelUrgencia = dto.NivelUrgencia,
            Estado = dto.Estado,
            IdPedido = dto.IdPedido,
            FechaGeneracion = DateTime.UtcNow
        };

        _context.Set<Alerta>().Add(alerta);

        await _context.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync(
            "AlertaCreada",
            alerta.IdAlerta
        );

        return ConvertirAResponseDto(alerta);
    }

    // Obtener todas las alertas
    public async Task<List<AlertaResponseDto>> ObtenerAlertasAsync()
    {
        var alertas = await _context.Set<Alerta>()
            .AsNoTracking()
            .OrderByDescending(a => a.FechaGeneracion)
            .ToListAsync();

        return alertas.Select(ConvertirAResponseDto).ToList();
    }

    // Obtener una alerta por ID
    public async Task<AlertaResponseDto?> ObtenerAlertaPorIdAsync(int id)
    {
        var alerta = await _context.Set<Alerta>()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAlerta == id);

        if (alerta == null)
            return null;

        return ConvertirAResponseDto(alerta);
    }

    // Actualizar una alerta
    public async Task<AlertaResponseDto?> ActualizarAlertaAsync(
        int id,
        AlertaUpdateDto dto)
    {
        var alerta = await _context.Set<Alerta>()
            .FirstOrDefaultAsync(a => a.IdAlerta == id);

        if (alerta == null)
            return null;

        alerta.Tipo = dto.Tipo;
        alerta.NivelUrgencia = dto.NivelUrgencia;
        alerta.Estado = dto.Estado;
        alerta.IdPedido = dto.IdPedido;

        await _context.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync(
            "AlertaActualizada",
            alerta.IdAlerta
        );

        return ConvertirAResponseDto(alerta);
    }

    // Eliminar una alerta
    public async Task<bool> EliminarAlertaAsync(int id)
    {
        var alerta = await _context.Set<Alerta>()
            .FirstOrDefaultAsync(a => a.IdAlerta == id);

        if (alerta == null)
            return false;

        _context.Set<Alerta>().Remove(alerta);

        await _context.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync(
            "AlertaEliminada",
            id
        );

        return true;
    }

    // Conversión manual de entidad a DTO
    private static AlertaResponseDto ConvertirAResponseDto(
        Alerta alerta)
    {
        return new AlertaResponseDto
        {
            IdAlerta = alerta.IdAlerta,
            Tipo = alerta.Tipo,
            NivelUrgencia = alerta.NivelUrgencia,
            FechaGeneracion = alerta.FechaGeneracion,
            Estado = alerta.Estado,
            IdPedido = alerta.IdPedido
        };
    }
}
