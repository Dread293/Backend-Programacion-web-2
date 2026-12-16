using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules;

[Authorize(Roles = "Administrador")]
[Route("api/[controller]")]
[ApiController]
public class RolController : ControllerBase
{
    private readonly RolService _service;

    public RolController(RolService service)
    {
        _service = service;
    }
        [HttpGet]
    public async Task<ActionResult<List<RolResponseDto>>> ObtenerRoles()
    {
        var roles = await _service.ObtenerRoles();
        return Ok(roles);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RolResponseDto>> ObtenerRol(int id)
    {
        try
        {
            var rol = await _service.ObtenerRol(id);
            return Ok(rol);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
        [HttpPost]
    public async Task<ActionResult> CrearRol(RolCreateDto dto)
    {
        try
        {
            var rol = await _service.CrearRol(dto);
            return CreatedAtAction(nameof(ObtenerRol), new { id = rol.RolId }, rol);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
        [HttpPatch("{id}")]
    public async Task<ActionResult> ModificarRol(int id, RolModifyDto dto)
    {
        try
        {
            var rol = await _service.ModificarRol(id, dto);
            return Ok(rol);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> EliminarRol(int id)
    {
        try
        {
            await _service.EliminarRol(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

}  