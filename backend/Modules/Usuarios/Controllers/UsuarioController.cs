using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules;

[Authorize(Roles = "Administrador")]
[Route("api/[controller]")]
[ApiController]
public class UsuarioController : ControllerBase
{
    private readonly UsuarioService _service;

    public UsuarioController(UsuarioService service)
    {
        _service = service;
    }
        // GET api/usuario            -> todos
    // GET api/usuario?rolId=2    -> filtrados por rol
    [HttpGet]
    public async Task<ActionResult<List<UsuarioResponseDto>>> ObtenerUsuarios([FromQuery] int? rolId)
    {
        var usuarios = await _service.ObtenerUsuarios(rolId);
        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UsuarioResponseDto>> ObtenerUsuario(int id)
    {
        try
        {
            var usuario = await _service.ObtenerUsuario(id);
            return Ok(usuario);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
    [HttpPost]
    public async Task<ActionResult> CrearUsuario(UsuarioCreateDto dto)
    {
        try
        {
            var usuario = await _service.CrearUsuario(dto);
            return CreatedAtAction(nameof(ObtenerUsuario), new { id = usuario.UsuarioId }, usuario);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
        [HttpPatch("{id}")]
    public async Task<ActionResult> ModificarUsuario(int id, UsuarioModifyDto dto)
    {
        try
        {
            var usuario = await _service.ModificarUsuario(id, dto);
            return Ok(usuario);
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

    [HttpPatch("{id}/rol")]
    public async Task<ActionResult> AsignarRol(int id, UsuarioAsignarRolDto dto)
    {
        try
        {
            var usuario = await _service.AsignarRol(id, dto);
            return Ok(usuario);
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
    public async Task<ActionResult> EliminarUsuario(int id)
    {
        // Id de quien hace la petición, tomado del JWT (para impedir que se elimine a sí mismo)
        if (!int.TryParse(User.FindFirstValue("sub"), out var idUsuarioActual))
            return Unauthorized(new { mensaje = "Token inválido." });

        try
        {
            await _service.EliminarUsuario(id, idUsuarioActual);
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