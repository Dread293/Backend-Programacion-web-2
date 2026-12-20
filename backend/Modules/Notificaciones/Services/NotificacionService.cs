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

    // Enviar notificacion a un usuario especifico
    public async Task EnviarNotificacionUsuario(
        int usuarioId,
        string mensaje)
    {
        await _hubContext.Clients
            .Group($"usuario_{usuarioId}")
            .SendAsync("RecibirNotificacion", mensaje);
    }

    // Crear una notificacion
    
    public async Task<NotificacionResponseDto> CrearNotificacionAsync(
        NotificacionCreateDto dto)
    {
        // Comprobar que el usuario destinatario existe y está activo.
        var usuarioExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.UsuarioId == dto.IdUsuario &&
                u.DeletedAt == null &&
                u.Estado != "Inactivo");

        if (!usuarioExiste)
        {
            throw new InvalidOperationException(
                "El usuario destinatario no existe o está inactivo.");
        }

        var notificacion = new NotificacionInterna
        {
            Tipo = dto.Tipo,
            Mensaje = dto.Mensaje,
            Fecha = DateTime.UtcNow,
            Leido = false,
            IdUsuario = dto.IdUsuario,
            IdPedido = dto.IdPedido
        };

        await _context.Set<NotificacionInterna>()
            .AddAsync(notificacion);

        await _context.SaveChangesAsync();

        await EnviarNotificacionUsuario(
            dto.IdUsuario,
            dto.Mensaje
        );

        return ConvertirAResponseDto(notificacion);
    }


    // Obtener todas las notificaciones
    public async Task<List<NotificacionResponseDto>>
        ObtenerNotificacionesAsync()
    {
        var notificaciones = await _context
            .Set<NotificacionInterna>()
            .AsNoTracking()
            .OrderByDescending(n => n.Fecha)
            .ToListAsync();

        return notificaciones
            .Select(ConvertirAResponseDto)
            .ToList();
    }

    // Obtener notificaciones de un usuario
    public async Task<List<NotificacionResponseDto>>
        ObtenerNotificacionesUsuarioAsync(int usuarioId)
    {
        var notificaciones = await _context
            .Set<NotificacionInterna>()
            .AsNoTracking()
            .Where(n => n.IdUsuario == usuarioId)
            .OrderByDescending(n => n.Fecha)
            .ToListAsync();

        return notificaciones
            .Select(ConvertirAResponseDto)
            .ToList();
    }

    // Obtener una notificacion por ID
    public async Task<NotificacionResponseDto?> ObtenerNotificacionPorIdAsync(
        int id)
    {
        var notificacion = await _context
            .Set<NotificacionInterna>()
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.IdNotificacion == id);

        if (notificacion == null)
            return null;

        return ConvertirAResponseDto(notificacion);
    }

    // Actualizar una notificacion
    // Actualizar una notificacion
    public async Task<NotificacionResponseDto?> ActualizarNotificacionAsync(
        int id,
        NotificacionUpdateDto dto)
    {
        var notificacion = await _context
            .Set<NotificacionInterna>()
            .FirstOrDefaultAsync(n => n.IdNotificacion == id);

        if (notificacion == null)
            return null;

        notificacion.Tipo = dto.Tipo;
        notificacion.Mensaje = dto.Mensaje;
        notificacion.IdPedido = dto.IdPedido;

        await _context.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync(
            "NotificacionActualizada",
            id
        );

        return ConvertirAResponseDto(notificacion);
    }

    // Marcar una notificacion como leida
    // Marcar una notificacion como leida
    public async Task<bool> MarcarComoLeidaAsync(
        int notificacionId,
        int usuarioId)
    {
        var notificacion = await _context
            .Set<NotificacionInterna>()
            .FirstOrDefaultAsync(n =>
                n.IdNotificacion == notificacionId &&
                n.IdUsuario == usuarioId);

        if (notificacion == null)
            return false;

        notificacion.Leido = true;

        await _context.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync(
            "NotificacionActualizada",
            notificacionId
        );

        return true;
    }

    // Eliminar una notificacion
    // Eliminar una notificacion
    public async Task<bool> EliminarNotificacionAsync(int id)
    {
        var notificacion = await _context
            .Set<NotificacionInterna>()
            .FirstOrDefaultAsync(n => n.IdNotificacion == id);

        if (notificacion == null)
            return false;

        _context.Set<NotificacionInterna>().Remove(notificacion);

        await _context.SaveChangesAsync();

        // Avisar a todos los clientes conectados que se eliminó una notificación.
        await _hubContext.Clients.All.SendAsync(
            "NotificacionEliminada",
            id
        );

        return true;
    }

    // Convertir entidad a DTO
    private static NotificacionResponseDto ConvertirAResponseDto(
        NotificacionInterna notificacion)
    {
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
}
