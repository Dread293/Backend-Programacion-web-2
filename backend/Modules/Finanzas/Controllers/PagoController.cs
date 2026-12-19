
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules;


[Authorize(Roles = "Administrador,Secretaria")]
[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Administrador")]
public class PagoController : ControllerBase
{
    private readonly PagoService _pagoService;

    public PagoController(PagoService pagoService)
    {
        _pagoService = pagoService;
    }

    [HttpPost]
    public async Task<IActionResult> CrearPago([FromBody] PagoCreateDto dto)
    {
        try
        {
            var resultado = await _pagoService.CrearPagoAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPagoPorId),
                new { id = resultado.IdPago },
                resultado
            );
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerPagos()
    {
        var pagos = await _pagoService.ObtenerPagosAsync();
        return Ok(pagos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPagoPorId(int id)
    {
        var pago = await _pagoService.ObtenerPagoPorIdAsync(id);

        if (pago == null)
            return NotFound(new { mensaje = "Pago no encontrado." });

        return Ok(pago);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarPago(
        int id,
        [FromBody] PagoUpdateDto dto)
    {
        try
        {
            var resultado = await _pagoService.ActualizarPagoAsync(id, dto);

            if (resultado == null)
                return NotFound(new { mensaje = "Pago no encontrado." });

            return Ok(resultado);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarPago(int id)
    {
        try
        {
            var eliminado = await _pagoService.EliminarPagoAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Pago no encontrado." });

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}
