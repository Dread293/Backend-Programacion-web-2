namespace backend.Modules;

public record PedidoProximoVencerResponseDto
(
    string? Codigo,
    string Cliente,
    DateTime? FechaEntrega,
    int DiasRestantes,
    string? Prioridad,
    string? Estado,
    decimal Total,
    decimal Saldo
);

public record VentasPeriodoResponseDto
(
    string Periodo,
    int CantidadPedidos,
    decimal TotalFacturado,
    decimal SaldoPendiente
);

public record IngresosPeriodoResponseDto
(
    string Periodo,
    int CantidadPagos,
    decimal TotalIngresos
);

public record PagosMetodoTipoResponseDto
(
    string Metodo,
    string Tipo,
    int Cantidad,
    decimal Total,
    decimal Porcentaje
);

public record ComprasPeriodoEstadoResponseDto
(
    string Periodo,
    string Estado,
    int CantidadCompras,
    decimal Total
);

public record StockMaterialAlmacenResponseDto
(
    int AlmacenId,
    string Almacen,
    int MaterialId,
    string? Material,
    string Categoria,
    string? Unidad,
    decimal Cantidad,
    decimal StockMinimo,
    bool BajoStock
);

public record MaterialBajoStockMinimoResponseDto
(
    int MaterialId,
    string? Material,
    string Categoria,
    string? Unidad,
    decimal StockActual,
    decimal StockMinimo,
    decimal Deficit
);
