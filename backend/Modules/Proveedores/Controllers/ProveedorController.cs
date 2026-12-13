using Microsoft.AspNetCore.Mvc;

namespace backend.Modules
{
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
        public async Task<ActionResult> CrearProveedor(ProveedorCreateDto proveedorDto)
        {
            try
            {
                //validaciones

                await _service.CrearProveedor(proveedorDto);

                return Created();

            }
            catch (Exception ex) // Especificar tipos de errores
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<ProveedorResponseDto>>> ObtenerProveedor()
        {
            try
            {
                var proveedores = await _service.ObtenerProveedor();

                return Ok(proveedores);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPatch("{idProveedor}")]
        public async Task<ActionResult> ModificarProveedor(int idProveedor, ProveedorModifyDto proveedorDto)
        {
            try
            {
                await _service.ModificarProveedor(idProveedor, proveedorDto);

                return Ok();
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
