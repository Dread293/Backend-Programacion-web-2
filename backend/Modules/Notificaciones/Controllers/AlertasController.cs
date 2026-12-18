using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules;

[ApiController]
[Route("api/alertas")]
[Authorize(Roles = "Administrador")]
public class AlertasController : ControllerBase
{
    private readonly AlertaService _alertaService;

    public AlertasController(AlertaService alertaService)
    {
        _alertaService = alertaService;
    }

    // POST: api/alertas
    [HttpPost]
    public async Task<IActionResult> CrearAlerta(
        [FromBody] AlertaCreateDto dto)
    {
        var resultado = await _alertaService.CrearAlertaAsync(dto);

        return CreatedAtAction(
            nameof(ObtenerAlertaPorId),
            new { id = resultado.IdAlerta },
            resultado
        );
    }

    // GET: api/alertas
    [HttpGet]
    public async Task<IActionResult> ObtenerAlertas()
    {
        var alertas = await _alertaService.ObtenerAlertasAsync();

        return Ok(alertas);
    }

    // GET: api/alertas/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerAlertaPorId(int id)
    {
        var alerta = await _alertaService.ObtenerAlertaPorIdAsync(id);

        if (alerta == null)
        {
            return NotFound(new
            {
                mensaje = "Alerta no encontrada."
            });
        }

        return Ok(alerta);
    }

    // PUT: api/alertas/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarAlerta(
        int id,
        [FromBody] AlertaUpdateDto dto)
    {
        var resultado = await _alertaService.ActualizarAlertaAsync(
            id,
            dto
        );

        if (resultado == null)
        {
            return NotFound(new
            {
                mensaje = "Alerta no encontrada."
            });
        }

        return Ok(resultado);
    }

    // DELETE: api/alertas/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarAlerta(int id)
    {
        var resultado = await _alertaService.EliminarAlertaAsync(id);

        if (!resultado)
        {
            return NotFound(new
            {
                mensaje = "Alerta no encontrada."
            });
        }

        return NoContent();
    }
}
