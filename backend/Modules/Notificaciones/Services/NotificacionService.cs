
using backend.Infrastructure.Data;
using backend.Infrastructure.WebSockets;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class NotificacionService
{
    private readonly IHubContext<NotificacionHub> _hubContext;
    private readonly ApplicationDbContext _context;

    public NotificacionService(
        IHubContext<NotificacionHub> hubContext,
        ApplicationDbContext context)
    {
        _hubContext = hubContext;
        _context = context;
    }

    // Enviar notificación a todos los clientes
    public async Task EnviarNotificacionGeneral(string mensaje)
    {
        await _hubContext.Clients.All.SendAsync(
            "RecibirNotificacion",
            mensaje
        );
    }

    // Enviar notificación a un usuario específico
    public async Task EnviarNotificacionUsuario(
        int usuarioId,
        string mensaje)
    {
        await _hubContext.Clients
            .Group($"usuario_{usuarioId}")
            .SendAsync("RecibirNotificacion", mensaje);
    }

    
public async Task<NotificacionResponseDto> CrearNotificacionAsync(
    NotificacionCreateDto dto)
{
    // Convertir DTO a entidad
    var notificacion = new NotificacionInterna
    {
        Tipo = dto.Tipo,
        Mensaje = dto.Mensaje,
        Fecha = DateTime.UtcNow,
        Leido = false,
        IdUsuario = dto.IdUsuario,
        IdPedido = dto.IdPedido
    };

    _context.Set<NotificacionInterna>().Add(notificacion);

    await _context.SaveChangesAsync();

    // Enviar notificación mediante SignalR
    await EnviarNotificacionUsuario(
        dto.IdUsuario,
        dto.Mensaje
    );

    // Convertir entidad a DTO de respuesta
    return new NotificacionResponseDto
    {
        IdNotificacion = notificacion.IdNotificacion,
        Tipo = notificacion.Tipo,
        Mensaje = notificacion.Mensaje,
        Fecha = notificacion.Fecha,
        Leido = notificacion.Leido,
        IdPedido = notificacion.IdPedido,
        IdUsuario = notificacion.IdUsuario
    };
}


    // Obtener las notificaciones de un usuario
    public async Task<List<NotificacionInterna>> ObtenerNotificacionesUsuarioAsync(
        int usuarioId)
    {
        return await _context.Set<NotificacionInterna>()
            .Where(n => n.IdUsuario == usuarioId)
            .OrderByDescending(n => n.Fecha)
            .ToListAsync();
    }

    // Marcar una notificación como leída
    public async Task<bool> MarcarComoLeidaAsync(
        int notificacionId,
        int usuarioId)
    {
        var notificacion = await _context.Set<NotificacionInterna>()
            .FirstOrDefaultAsync(n =>
                n.IdNotificacion == notificacionId &&
                n.IdUsuario == usuarioId);

        if (notificacion == null)
            return false;

        notificacion.Leido = true;

        await _context.SaveChangesAsync();

        return true;
    }

}
