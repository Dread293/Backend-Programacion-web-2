
using Microsoft.AspNetCore.SignalR;

namespace backend.Infrastructure.WebSockets;

public class NotificacionHub : Hub
{
    public async Task EnviarNotificacion(string mensaje)
    {
        await Clients.All.SendAsync(
            "RecibirNotificacion",
            mensaje
        );
    }

    public async Task UnirseAUsuario(int usuarioId)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"usuario_{usuarioId}"
        );
    }
}
