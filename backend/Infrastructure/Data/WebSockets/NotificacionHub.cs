using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace backend.Infrastructure.WebSockets;

[Authorize]
public class NotificacionHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        // Obtener el ID del usuario desde el JWT autenticado.
        var usuarioId = Context.User?.FindFirst("sub")?.Value;

        // Comprobar que el identificador sea válido.
        if (!int.TryParse(usuarioId, out var idUsuario))
        {
            Context.Abort();
            return;
        }

        // Incorporar automáticamente la conexión a su propio grupo.
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            $"usuario_{idUsuario}"
        );

        await base.OnConnectedAsync();
    }
}
