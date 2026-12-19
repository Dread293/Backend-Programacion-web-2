using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules
{
    [Authorize(Roles = "Administrador,Secretaria")]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly ReporteService _service;

        public ReportesController(ReporteService service)
        {
            _service = service;
        }
        [Authorize(Roles = "Administrador,Secretaria")]
        [HttpGet("pedidos-proximos-vencer")]
        public async Task<ActionResult<List<PedidoProximoVencerResponseDto>>> ObtenerPedidosProximosVencer([FromQuery] int? dias)
        {
            try
            {
                var reporte = await _service.ObtenerPedidosProximosVencer(dias);
                return Ok(reporte);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
        [Authorize(Roles = "Administrador,Secretaria")]
        [HttpGet("ventas-periodo")]
        public async Task<ActionResult<List<VentasPeriodoResponseDto>>> ObtenerVentasPorPeriodo(
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta,
            [FromQuery] string? agrupacion)
        {
            try
            {
                var reporte = await _service.ObtenerVentasPorPeriodo(desde, hasta, agrupacion);
                return Ok(reporte);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
        [Authorize(Roles = "Administrador")]
        [HttpGet("ingresos-periodo")]
        public async Task<ActionResult<List<IngresosPeriodoResponseDto>>> ObtenerIngresosPorPeriodo(
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta,
            [FromQuery] string? agrupacion)
        {
            try
            {
                var reporte = await _service.ObtenerIngresosPorPeriodo(desde, hasta, agrupacion);
                return Ok(reporte);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
        [Authorize(Roles = "Administrador,Secretaria")]
        [HttpGet("pagos-metodo-tipo")]
        public async Task<ActionResult<List<PagosMetodoTipoResponseDto>>> ObtenerPagosPorMetodoTipo(
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta)
        {
            try
            {
                var reporte = await _service.ObtenerPagosPorMetodoTipo(desde, hasta);
                return Ok(reporte);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
        [Authorize(Roles = "Administrador")]
        [HttpGet("compras-periodo-estado")]
        public async Task<ActionResult<List<ComprasPeriodoEstadoResponseDto>>> ObtenerComprasPorPeriodoEstado(
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta,
            [FromQuery] string? agrupacion)
        {
            try
            {
                var reporte = await _service.ObtenerComprasPorPeriodoEstado(desde, hasta, agrupacion);
                return Ok(reporte);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
        [Authorize(Roles = "Administrador,PersonalTaller")]
        [HttpGet("stock-material-almacen")]
        public async Task<ActionResult<List<StockMaterialAlmacenResponseDto>>> ObtenerStockPorMaterialAlmacen(
            [FromQuery] int? almacenId,
            [FromQuery] int? categoriaId)
        {
            try
            {
                var reporte = await _service.ObtenerStockPorMaterialAlmacen(almacenId, categoriaId);
                return Ok(reporte);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
        [Authorize(Roles = "Administrador,PersonalTaller")]       
        [HttpGet("materiales-bajo-stock-minimo")]
        public async Task<ActionResult<List<MaterialBajoStockMinimoResponseDto>>> ObtenerMaterialesBajoStockMinimo([FromQuery] int? categoriaId)
        {
            try
            {
                var reporte = await _service.ObtenerMaterialesBajoStockMinimo(categoriaId);
                return Ok(reporte);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
