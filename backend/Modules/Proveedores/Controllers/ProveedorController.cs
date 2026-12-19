using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Modules
{
    // CLASE: reemplaza el [Authorize] que ya tiene
    [Authorize(Roles = "Administrador")]    
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedorController : ControllerBase
    {
        private readonly ProveedorService _service;

        public ProveedorController(ProveedorService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<ProveedorResponseDto>> CrearProveedor(ProveedorCreateDto proveedorDto)
        {
            try
            {
                var proveedor = await _service.CrearProveedor(proveedorDto);

                return CreatedAtAction(
                    nameof(ObtenerProveedorPorId),
                    new { idProveedor = proveedor.ProveedorId },
                    proveedor);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<ProveedorResponseDto>>> ObtenerProveedor()
        {
            var proveedores = await _service.ObtenerProveedor();

            return Ok(proveedores);
        }

        [HttpGet("{idProveedor:int}")]
        public async Task<ActionResult<ProveedorResponseDto>> ObtenerProveedorPorId(int idProveedor)
        {
            try
            {
                var proveedor = await _service.ObtenerProveedorPorId(idProveedor);

                return Ok(proveedor);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }

        [HttpPatch("{idProveedor:int}")]
        public async Task<ActionResult<ProveedorResponseDto>> ModificarProveedor(int idProveedor, ProveedorModifyDto proveedorDto)
        {
            try
            {
                var proveedor = await _service.ModificarProveedor(idProveedor, proveedorDto);

                return Ok(proveedor);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{idProveedor:int}")]
        public async Task<ActionResult> EliminarProveedor(int idProveedor)
        {
            try
            {
                await _service.EliminarProveedor(idProveedor);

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
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{idProveedor:int}/materiales")]
        public async Task<ActionResult<List<ProveedorMaterialResponseDto>>> ObtenerMaterialesProveedor(int idProveedor)
        {
            try
            {
                var materiales = await _service.ObtenerMaterialesProveedor(idProveedor);

                return Ok(materiales);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }
    }
}
