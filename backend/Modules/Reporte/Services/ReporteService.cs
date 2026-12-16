using backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Modules;

public class ReporteService
{
    private static readonly string[] EstadosExcluidosProximosVencer = { "cancelado", "entregado" };
    private static readonly string[] EstadosExcluidosVentas = { "cancelado" };

    private readonly ApplicationDbContext _context;

    public ReporteService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PedidoProximoVencerResponseDto>> ObtenerPedidosProximosVencer(int? dias)
    {
        var diasUmbral = dias ?? 7;
        if (diasUmbral < 0)
            throw new InvalidOperationException("Los días deben ser mayor o igual a 0.");

        var hoy = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
        var limite = hoy.AddDays(diasUmbral + 1);

        var pedidos = await _context.Pedidos
            .AsNoTracking()
            .Where(x =>
                x.FechaEntrega != null &&
                x.FechaEntrega >= hoy &&
                x.FechaEntrega < limite &&
                (x.Estado == null || !EstadosExcluidosProximosVencer.Contains(x.Estado.ToLower())))
            .OrderBy(x => x.FechaEntrega)
            .Select(x => new
            {
                x.Codigo,
                Cliente = x.Cliente == null
                    ? "Sin cliente"
                    : (x.Cliente.Empresa ?? x.Cliente.Nombre ?? "Sin cliente"),
                x.FechaEntrega,
                x.Prioridad,
                x.Estado,
                Total = x.Total ?? 0,
                Saldo = x.Saldo ?? 0
            })
            .ToListAsync();

        return pedidos
            .Select(x => new PedidoProximoVencerResponseDto(
                Codigo: x.Codigo,
                Cliente: x.Cliente,
                FechaEntrega: x.FechaEntrega,
                DiasRestantes: (x.FechaEntrega!.Value.Date - hoy).Days,
                Prioridad: x.Prioridad,
                Estado: x.Estado,
                Total: x.Total,
                Saldo: x.Saldo))
            .ToList();
    }

    public async Task<List<VentasPeriodoResponseDto>> ObtenerVentasPorPeriodo(DateTime? desde, DateTime? hasta, string? agrupacion)
    {
        var (inicio, finExclusivo) = ResolverRango(desde, hasta);
        var agruparPorDia = ValidarAgrupacion(agrupacion);

        var pedidos = await _context.Pedidos
            .AsNoTracking()
            .Where(x =>
                x.FechaPedido != null &&
                x.FechaPedido >= inicio &&
                x.FechaPedido < finExclusivo &&
                (x.Estado == null || !EstadosExcluidosVentas.Contains(x.Estado.ToLower())))
            .Select(x => new
            {
                Fecha = x.FechaPedido!.Value,
                Total = x.Total ?? 0,
                Saldo = x.Saldo ?? 0
            })
            .ToListAsync();

        return pedidos
            .GroupBy(x => ObtenerPeriodo(x.Fecha, agruparPorDia))
            .OrderBy(g => g.Key)
            .Select(g => new VentasPeriodoResponseDto(
                Periodo: g.Key,
                CantidadPedidos: g.Count(),
                TotalFacturado: g.Sum(x => x.Total),
                SaldoPendiente: g.Sum(x => x.Saldo)))
            .ToList();
    }

    public async Task<List<IngresosPeriodoResponseDto>> ObtenerIngresosPorPeriodo(DateTime? desde, DateTime? hasta, string? agrupacion)
    {
        var (inicio, finExclusivo) = ResolverRango(desde, hasta);
        var agruparPorDia = ValidarAgrupacion(agrupacion);

        var pagos = await _context.Pagos
            .AsNoTracking()
            .Where(x =>
                x.Fecha != null &&
                x.Fecha >= inicio &&
                x.Fecha < finExclusivo)
            .Select(x => new
            {
                Fecha = x.Fecha!.Value,
                Monto = x.Monto ?? 0
            })
            .ToListAsync();

        return pagos
            .GroupBy(x => ObtenerPeriodo(x.Fecha, agruparPorDia))
            .OrderBy(g => g.Key)
            .Select(g => new IngresosPeriodoResponseDto(
                Periodo: g.Key,
                CantidadPagos: g.Count(),
                TotalIngresos: g.Sum(x => x.Monto)))
            .ToList();
    }

    public async Task<List<PagosMetodoTipoResponseDto>> ObtenerPagosPorMetodoTipo(DateTime? desde, DateTime? hasta)
    {
        var (inicio, finExclusivo) = ResolverRango(desde, hasta);

        var pagos = await _context.Pagos
            .AsNoTracking()
            .Where(x =>
                x.Fecha != null &&
                x.Fecha >= inicio &&
                x.Fecha < finExclusivo)
            .Select(x => new
            {
                Metodo = string.IsNullOrWhiteSpace(x.Metodo) ? "Sin especificar" : x.Metodo,
                Tipo = string.IsNullOrWhiteSpace(x.Tipo) ? "Sin especificar" : x.Tipo,
                Monto = x.Monto ?? 0
            })
            .ToListAsync();

        var totalGeneral = pagos.Sum(x => x.Monto);

        return pagos
            .GroupBy(x => new { x.Metodo, x.Tipo })
            .OrderByDescending(g => g.Sum(x => x.Monto))
            .Select(g =>
            {
                var total = g.Sum(x => x.Monto);
                var porcentaje = totalGeneral == 0
                    ? 0
                    : Math.Round(total / totalGeneral * 100, 2);

                return new PagosMetodoTipoResponseDto(
                    Metodo: g.Key.Metodo!,
                    Tipo: g.Key.Tipo!,
                    Cantidad: g.Count(),
                    Total: total,
                    Porcentaje: porcentaje);
            })
            .ToList();
    }

    public async Task<List<ComprasPeriodoEstadoResponseDto>> ObtenerComprasPorPeriodoEstado(DateTime? desde, DateTime? hasta, string? agrupacion)
    {
        var (inicio, finExclusivo) = ResolverRango(desde, hasta);
        var agruparPorDia = ValidarAgrupacion(agrupacion);

        var inicioUtc = new DateTimeOffset(inicio);
        var finExclusivoUtc = new DateTimeOffset(finExclusivo);

        var compras = await _context.Compras
            .AsNoTracking()
            .Where(x =>
                x.DeletedAt == null &&
                x.FechaCompra >= inicioUtc &&
                x.FechaCompra < finExclusivoUtc)
            .Select(x => new
            {
                x.FechaCompra,
                x.Estado,
                x.Total
            })
            .ToListAsync();

        return compras
            .GroupBy(x => new
            {
                Periodo = ObtenerPeriodo(x.FechaCompra.UtcDateTime, agruparPorDia),
                x.Estado
            })
            .OrderBy(g => g.Key.Periodo)
            .ThenBy(g => g.Key.Estado)
            .Select(g => new ComprasPeriodoEstadoResponseDto(
                Periodo: g.Key.Periodo,
                Estado: g.Key.Estado,
                CantidadCompras: g.Count(),
                Total: g.Sum(x => x.Total)))
            .ToList();
    }

    public async Task<List<StockMaterialAlmacenResponseDto>> ObtenerStockPorMaterialAlmacen(int? almacenId, int? categoriaId)
    {
        return await _context.StocksAlmacen
            .AsNoTracking()
            .Where(x =>
                x.Material.DeletedAt == null &&
                x.Almacen.DeletedAt == null &&
                (almacenId == null || x.IdAlmacen == almacenId.Value) &&
                (categoriaId == null || x.Material.IdCategoria == categoriaId.Value))
            .OrderBy(x => x.Almacen.Nombre)
            .ThenBy(x => x.Material.Nombre)
            .Select(x => new StockMaterialAlmacenResponseDto(
                AlmacenId: x.IdAlmacen,
                Almacen: x.Almacen.Nombre,
                MaterialId: x.IdMaterial,
                Material: x.Material.Nombre,
                Categoria: x.Material.Categoria.Nombre,
                Unidad: x.Material.Unidad,
                Cantidad: x.Cantidad,
                StockMinimo: x.StockMinimo,
                BajoStock: x.Cantidad < x.StockMinimo))
            .ToListAsync();
    }

    public async Task<List<MaterialBajoStockMinimoResponseDto>> ObtenerMaterialesBajoStockMinimo(int? categoriaId)
    {
        return await _context.Materiales
            .AsNoTracking()
            .Where(x =>
                x.DeletedAt == null &&
                x.StockActual != null &&
                x.StockMinimo != null &&
                x.StockActual < x.StockMinimo &&
                (categoriaId == null || x.IdCategoria == categoriaId.Value))
            .OrderByDescending(x => (x.StockMinimo ?? 0) - (x.StockActual ?? 0))
            .Select(x => new MaterialBajoStockMinimoResponseDto(
                MaterialId: x.IdMaterial,
                Material: x.Nombre,
                Categoria: x.Categoria.Nombre,
                Unidad: x.Unidad,
                StockActual: x.StockActual ?? 0,
                StockMinimo: x.StockMinimo ?? 0,
                Deficit: (x.StockMinimo ?? 0) - (x.StockActual ?? 0)))
            .ToListAsync();
    }

    private static (DateTime inicio, DateTime finExclusivo) ResolverRango(DateTime? desde, DateTime? hasta)
    {
        var hoy = DateTime.Today;

        var fechaHasta = hasta?.Date ?? (desde?.Date.AddDays(30) ?? hoy);
        var fechaDesde = desde?.Date ?? (hasta != null ? fechaHasta.AddDays(-30) : hoy.AddDays(-30));

        if (fechaDesde > fechaHasta)
            throw new InvalidOperationException("La fecha 'desde' no puede ser mayor que la fecha 'hasta'.");

        return (
            DateTime.SpecifyKind(fechaDesde, DateTimeKind.Utc),
            DateTime.SpecifyKind(fechaHasta.AddDays(1), DateTimeKind.Utc));
    }

    private static bool ValidarAgrupacion(string? agrupacion)
    {
        if (string.IsNullOrWhiteSpace(agrupacion))
            return false;

        var valor = agrupacion.Trim().ToLower();
        return valor switch
        {
            "mes" => false,
            "dia" => true,
            _ => throw new InvalidOperationException("La agrupación debe ser 'dia' o 'mes'.")
        };
    }

    private static string ObtenerPeriodo(DateTime fecha, bool agruparPorDia)
    {
        return agruparPorDia
            ? fecha.ToString("yyyy-MM-dd")
            : fecha.ToString("yyyy-MM");
    }
}
