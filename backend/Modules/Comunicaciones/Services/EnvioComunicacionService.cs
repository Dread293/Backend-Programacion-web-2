using backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using backend.Infrastructure.WebSockets;
using Microsoft.AspNetCore.SignalR;

namespace backend.Modules;

public class EnvioComunicacionService
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<NotificacionHub> _hubContext;

    public EnvioComunicacionService(
    ApplicationDbContext context,
    IHubContext<NotificacionHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    // Crear envio de comunicacion
    public async Task<EnvioComunicacionResponseDto> CrearEnvioAsync(
    EnvioComunicacionCreateDto dto,
    int idUsuarioRemitente)
    {
        var remitenteExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.UsuarioId == idUsuarioRemitente &&
                u.DeletedAt == null &&
                u.Estado != "Inactivo");

        if (!remitenteExiste)
        {
            throw new InvalidOperationException(
                "El usuario remitente no existe o está inactivo.");
        }
        string alcance = dto.TipoAlcance?.Trim().ToUpperInvariant() ?? "";

        switch (alcance)
        {
            case "GENERAL":
                if (dto.IdUsuarioDestinatario != null ||
                    dto.IdRolDestino != null)
                {
                    throw new InvalidOperationException(
                        "Una comunicación GENERAL no debe tener destinatario individual ni rol."
                    );
                }
                break;

            case "INDIVIDUAL":
                if (dto.IdUsuarioDestinatario == null ||
                    dto.IdRolDestino != null)
                {
                    throw new InvalidOperationException(
                        "Una comunicación INDIVIDUAL requiere un usuario destinatario y no debe tener un rol."
                    );
                }

                bool usuarioExiste = await _context.Usuarios.AnyAsync(u =>
                    u.UsuarioId == dto.IdUsuarioDestinatario &&
                    u.DeletedAt == null &&
                    u.Estado != "Inactivo");

                if (!usuarioExiste)
                    throw new InvalidOperationException(
                        "El usuario destinatario no existe o está eliminado."
                    );

                break;

            case "ROL":
                if (dto.IdRolDestino == null ||
                    dto.IdUsuarioDestinatario != null)
                {
                    throw new InvalidOperationException(
                        "Una comunicación ROL requiere un rol destinatario y no debe tener un usuario individual."
                    );
                }

                bool rolExiste = await _context.Set<Rol>().AnyAsync(r =>
                    r.RolId == dto.IdRolDestino &&
                    r.DeletedAt == null);

                if (!rolExiste)
                    throw new InvalidOperationException(
                        "El rol destinatario no existe o está eliminado."
                    );

                break;

            default:
                throw new InvalidOperationException(
                    "El alcance debe ser GENERAL, INDIVIDUAL o ROL."
                );
        }
        var envio = new EnvioComunicacion
        {
            IdUsuarioRemitente = idUsuarioRemitente,
            IdUsuarioDestinatario = dto.IdUsuarioDestinatario,
            IdRolDestino = dto.IdRolDestino,
            IdPedido = dto.IdPedido,
            TipoAlcance = alcance,
            Canal = dto.Canal,
            Destinatario = dto.Destinatario,
            Asunto = dto.Asunto,
            Mensaje = dto.Mensaje,
            FechaEnvio = DateTime.UtcNow,
            Estado = "ENVIADO",
            Leido = false,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Set<EnvioComunicacion>().AddAsync(envio);
        await _context.SaveChangesAsync();

        // Enviar la comunicación mediante SignalR.
        await NotificarDestinatariosAsync(envio);

        return await ConvertirAResponseDtoAsync(envio, idUsuarioRemitente);
    }

    // Obtener todos los envíos (Administrador)
    public async Task<List<EnvioComunicacionResponseDto>> ObtenerEnviosAdministradorAsync(
    int idUsuario)
    {
        var envios = await _context.EnviosComunicacion
            .AsNoTracking()
            .OrderByDescending(e => e.FechaEnvio)
            .ToListAsync();

        var resultados = new List<EnvioComunicacionResponseDto>();

        foreach (var envio in envios)
        {
            var dto = await ConvertirAResponseDtoAsync(envio, idUsuario);
            resultados.Add(dto);
        }

        return resultados;
    }

    // Obtener todos los envios
    public async Task<List<EnvioComunicacionResponseDto>> ObtenerEnviosAsync(
    int idUsuario)
    {
        // Obtener el usuario autenticado y comprobar su estado.
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Where(u =>
                u.UsuarioId == idUsuario &&
                u.DeletedAt == null &&
                u.Estado != "Inactivo")
            .Select(u => new
            {
                u.RolId,
                RolActivo = u.Rol != null &&
                            u.Rol.DeletedAt == null
            })
            .FirstOrDefaultAsync();

        if (usuario == null)
            return new List<EnvioComunicacionResponseDto>();

        // Solo utilizar el rol si sigue activo.
        var rolId = usuario.RolActivo ? usuario.RolId : null;

        // Consultar únicamente las comunicaciones visibles para el usuario.
        var envios = await _context.Set<EnvioComunicacion>()
            .Where(e =>
                e.IdUsuarioRemitente == idUsuario ||
                e.TipoAlcance.ToUpper() == "GENERAL" ||
                (e.TipoAlcance.ToUpper() == "INDIVIDUAL" &&
                e.IdUsuarioDestinatario == idUsuario) ||
                (e.TipoAlcance.ToUpper() == "ROL" &&
                e.IdRolDestino == rolId)
            )
            .OrderByDescending(e => e.FechaEnvio)
            .ToListAsync();

        var resultados = new List<EnvioComunicacionResponseDto>();

        foreach (var envio in envios)
        {
            var dto = await ConvertirAResponseDtoAsync(envio, idUsuario);
            resultados.Add(dto);
        }

        return resultados;
    }

    // Obtener envio por ID
    public async Task<EnvioComunicacionResponseDto?> ObtenerEnvioPorIdAsync(
    int id,
    int idUsuario,
    bool esAdministrador)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Where(u =>
                u.UsuarioId == idUsuario &&
                u.DeletedAt == null)
            .Select(u => new
            {
                u.RolId,
                RolActivo = u.Rol != null &&
                            u.Rol.DeletedAt == null
            })
            .FirstOrDefaultAsync();

        if (usuario == null)
            return null;

        var rolId = usuario.RolActivo ? usuario.RolId : null;

        var envio = await _context.Set<EnvioComunicacion>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.IdEnvio == id &&
                (
                    esAdministrador ||
                    e.IdUsuarioRemitente == idUsuario ||
                    e.TipoAlcance.ToUpper() == "GENERAL" ||
                    (e.TipoAlcance.ToUpper() == "INDIVIDUAL" &&
                    e.IdUsuarioDestinatario == idUsuario) ||
                    (e.TipoAlcance.ToUpper() == "ROL" &&
                    e.IdRolDestino == rolId)
                )
            );

        if (envio == null)
            return null;

        return await ConvertirAResponseDtoAsync(envio, idUsuario);
    }

    // Actualizar envio
    // Actualizar envio
    public async Task<EnvioComunicacionResponseDto?> ActualizarEnvioAsync(
        int id,
        EnvioComunicacionUpdateDto dto,
        int idUsuario,
        bool esAdministrador)
    {
        var envio = await _context.Set<EnvioComunicacion>()
            .FirstOrDefaultAsync(e => e.IdEnvio == id);

        if (envio == null)
            return null;

        if (!esAdministrador && envio.IdUsuarioRemitente != idUsuario)
            return null;

        if (esAdministrador && !string.IsNullOrWhiteSpace(dto.Estado))
        {
            var nuevoEstado = dto.Estado.Trim().ToUpperInvariant();

            if (nuevoEstado != "ENVIADO" && nuevoEstado != "CANCELADO")
            {
                throw new InvalidOperationException(
                    "El estado debe ser ENVIADO o CANCELADO.");
            }

            envio.Estado = nuevoEstado;
        }

        envio.Canal = dto.Canal;
        envio.Destinatario = dto.Destinatario;
        envio.Asunto = dto.Asunto;
        envio.Mensaje = dto.Mensaje;
        envio.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await NotificarCambioEnvioAsync(
            envio,
            "ComunicacionActualizada"
        );

        return await ConvertirAResponseDtoAsync(envio, idUsuario);
    }

        // Marcar envio como leido
    public async Task<bool> MarcarComoLeidoAsync(
        int id,
        int idUsuario)
    {
        var envio = await _context.EnviosComunicacion
            .FirstOrDefaultAsync(e => e.IdEnvio == id);

        if (envio == null)
            return false;

        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Where(u =>
                u.UsuarioId == idUsuario &&
                u.DeletedAt == null)
            .Select(u => new
            {
                u.RolId,
                RolActivo = u.Rol != null &&
                            u.Rol.DeletedAt == null
            })
            .FirstOrDefaultAsync();

        if (usuario == null)
            return false;

        var rolId = usuario.RolActivo ? usuario.RolId : null;
        string alcance = envio.TipoAlcance?.ToUpperInvariant() ?? "";

        bool puedeLeer =
            alcance == "GENERAL" ||
            (alcance == "INDIVIDUAL" &&
            envio.IdUsuarioDestinatario == idUsuario) ||
            (alcance == "ROL" &&
            envio.IdRolDestino == rolId);

        if (!puedeLeer)
            return false;

        var lectura = await _context.LecturasEnvios
            .FirstOrDefaultAsync(l =>
                l.IdEnvio == id &&
                l.IdUsuario == idUsuario);

        if (lectura == null)
        {
            lectura = new LecturaEnvio
            {
                IdEnvio = id,
                IdUsuario = idUsuario,
                FechaLectura = DateTime.UtcNow
            };

            await _context.LecturasEnvios.AddAsync(lectura);
            await _context.SaveChangesAsync();
        }

        // Actualizar las demás sesiones del mismo usuario.
        await _hubContext.Clients
            .Group($"usuario_{idUsuario}")
            .SendAsync("ComunicacionLeida", id);

        return true;
    }


    public async Task<bool> ExisteEnvioAsync(int id)
    {
        return await _context.EnviosComunicacion
            .AnyAsync(e => e.IdEnvio == id);
    }

    // Eliminar envio
    // Eliminar envio
    public async Task<bool> EliminarEnvioAsync(int id)
    {
        var envio = await _context.EnviosComunicacion
            .FirstOrDefaultAsync(e => e.IdEnvio == id);

        if (envio == null)
            return false;

        bool tieneNotificaciones = await _context.NotificacionesInternas
            .AnyAsync(n => n.IdEnvio == id);

        if (tieneNotificaciones)
            return false;

        // Guardar los destinatarios antes de eliminar el envío.
        var usuariosNotificados =
            await ObtenerUsuariosNotificadosAsync(envio);

        var lecturas = await _context.LecturasEnvios
            .Where(l => l.IdEnvio == id)
            .ToListAsync();

        _context.LecturasEnvios.RemoveRange(lecturas);
        _context.EnviosComunicacion.Remove(envio);

        await _context.SaveChangesAsync();

        foreach (var usuarioId in usuariosNotificados)
        {
            await _hubContext.Clients
                .Group($"usuario_{usuarioId}")
                .SendAsync("ComunicacionEliminada", id);
        }

        return true;
    }

    private async Task NotificarDestinatariosAsync(
    EnvioComunicacion envio)
    {
        List<int> destinatarios;

        string alcance = envio.TipoAlcance?.ToUpperInvariant() ?? "";

        switch (alcance)
        {
            case "GENERAL":
                destinatarios = await _context.Usuarios
                    .Where(u =>
                            u.DeletedAt == null &&
                            u.Estado != "Inactivo")
                    .Select(u => u.UsuarioId)
                    .ToListAsync();
                break;

            case "INDIVIDUAL":
                destinatarios = envio.IdUsuarioDestinatario.HasValue
                    ? new List<int> { envio.IdUsuarioDestinatario.Value }
                    : new List<int>();
                break;

            case "ROL":
                destinatarios = await _context.Usuarios
                    .Where(u =>
                            u.RolId == envio.IdRolDestino &&
                            u.DeletedAt == null &&
                            u.Estado != "Inactivo" &&
                            u.Rol != null &&
                            u.Rol.DeletedAt == null)
                    .Select(u => u.UsuarioId)
                    .ToListAsync();
                break;

            default:
                destinatarios = new List<int>();
                break;
        }

        foreach (var usuarioId in destinatarios.Distinct())
        {
            var comunicacion = await ConvertirAResponseDtoAsync(
                envio,
                usuarioId
            );

            await _hubContext.Clients
                .Group($"usuario_{usuarioId}")
                .SendAsync("RecibirComunicacion", comunicacion);
        }
    }



    // Obtener destinatarios y remitente de una comunicación.
private async Task<List<int>> ObtenerUsuariosNotificadosAsync(
    EnvioComunicacion envio)
{
    List<int> destinatarios;

    string alcance = envio.TipoAlcance?.ToUpperInvariant() ?? "";

    switch (alcance)
    {
        case "GENERAL":
            destinatarios = await _context.Usuarios
                .Where(u =>
                    u.DeletedAt == null &&
                    u.Estado != "Inactivo")
                .Select(u => u.UsuarioId)
                .ToListAsync();
            break;

        case "INDIVIDUAL":
            destinatarios = envio.IdUsuarioDestinatario.HasValue
                ? new List<int> { envio.IdUsuarioDestinatario.Value }
                : new List<int>();
            break;

        case "ROL":
            destinatarios = await _context.Usuarios
                .Where(u =>
                    u.RolId == envio.IdRolDestino &&
                    u.DeletedAt == null &&
                    u.Estado != "Inactivo" &&
                    u.Rol != null &&
                    u.Rol.DeletedAt == null)
                .Select(u => u.UsuarioId)
                .ToListAsync();
            break;

        default:
            destinatarios = new List<int>();
            break;
    }

    // El remitente también debe actualizar su propia lista.
        destinatarios.Add(envio.IdUsuarioRemitente);

        return destinatarios.Distinct().ToList();
    }

    // Notificar cambios de una comunicación a quienes pueden verla.
    private async Task NotificarCambioEnvioAsync(
        EnvioComunicacion envio,
        string evento)
    {
        var usuarios = await ObtenerUsuariosNotificadosAsync(envio);

        foreach (var usuarioId in usuarios)
        {
            await _hubContext.Clients
                .Group($"usuario_{usuarioId}")
                .SendAsync(evento, envio.IdEnvio);
        }
    }
    private async Task<EnvioComunicacionResponseDto> ConvertirAResponseDtoAsync(
    EnvioComunicacion envio,
    int idUsuario)
    {
        var lectura = await _context.LecturasEnvios
            .AsNoTracking()
            .FirstOrDefaultAsync(l =>
                l.IdEnvio == envio.IdEnvio &&
                l.IdUsuario == idUsuario);

        return new EnvioComunicacionResponseDto
        {
            IdEnvio = envio.IdEnvio,
            IdUsuarioRemitente = envio.IdUsuarioRemitente,
            IdUsuarioDestinatario = envio.IdUsuarioDestinatario,
            IdRolDestino = envio.IdRolDestino,
            IdPedido = envio.IdPedido,
            TipoAlcance = envio.TipoAlcance,
            Canal = envio.Canal,
            Destinatario = envio.Destinatario,
            Asunto = envio.Asunto,
            Mensaje = envio.Mensaje,
            FechaEnvio = envio.FechaEnvio,
            Estado = envio.Estado,
            Leido = lectura != null,
            FechaLectura = lectura?.FechaLectura,
            CreatedAt = envio.CreatedAt,
            UpdatedAt = envio.UpdatedAt
        };

        
    }
}
