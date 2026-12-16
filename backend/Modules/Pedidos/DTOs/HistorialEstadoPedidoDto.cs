namespace backend.Modules;

public record HistorialEstadoPedidoResponseDto(
    int IdHistorial, int IdPedido, int IdUsuario,
    string? EstadoAnterior, string EstadoNuevo,
    DateTime FechaCambio, string? Observacion
);
