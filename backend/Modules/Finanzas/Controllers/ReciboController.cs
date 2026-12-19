
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules;


[Authorize(Roles = "Administrador,Secretaria")]
[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Administrador")]
public class ReciboController : ControllerBase
{
    private readonly ReciboService _reciboService;

    public ReciboController(ReciboService reciboService)
    {
        _reciboService = reciboService;
    }

    [HttpPost]
    public async Task<IActionResult> CrearRecibo(
        [FromBody] ReciboCreateDto dto)
    {
        try
        {
            var resultado = await _reciboService.CrearReciboAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerReciboPorId),
                new { id = resultado.IdRecibo },
                resultado
            );
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerRecibos()
    {
        var recibos = await _reciboService.ObtenerRecibosAsync();
        return Ok(recibos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerReciboPorId(int id)
    {
        var recibo = await _reciboService.ObtenerReciboPorIdAsync(id);

        if (recibo == null)
            return NotFound(new { mensaje = "Recibo no encontrado." });

        return Ok(recibo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarRecibo(
        int id,
        [FromBody] ReciboUpdateDto dto)
    {
        try
        {
            var resultado = await _reciboService.ActualizarReciboAsync(id, dto);

            if (resultado == null)
                return NotFound(new { mensaje = "Recibo no encontrado." });

            return Ok(resultado);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarRecibo(int id)
    {
        var eliminado = await _reciboService.EliminarReciboAsync(id);

        if (!eliminado)
            return NotFound(new { mensaje = "Recibo no encontrado." });

        return NoContent();
    }
}
