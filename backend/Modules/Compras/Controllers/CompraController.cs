using Microsoft.AspNetCore.Mvc;

namespace backend.Modules
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompraController : ControllerBase
    {
        private readonly CompraService _service;

        public CompraController(CompraService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult> CrearCompra(CompraCreateDto compraDto)
        {
            try
            {
                //validaciones

                var usuarioId = 1; //Se obtendra mas adelante

                await _service.CrearCompra(compraDto, usuarioId);

                return Created();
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

        [HttpGet]
        public async Task<ActionResult<List<CompraResponseDto>>> ObtenerCompras()
        {
            try
            {
                var compras = await _service.ObtenerCompras();

                return Ok(compras);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPatch("{idCompra:int}")]
        public async Task<ActionResult> ModificarCompra(int idCompra, CompraModifyDto compraDto)
        {
            try
            {
                await _service.ModificarCompra(idCompra, compraDto);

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

        [HttpPatch("{idCompra:int}/detalles/{idDetalle:int}")]
        public async Task<ActionResult> ModificarDetalleCompra(int idCompra, int idDetalle, DetalleCompraModifyDto detalleDto)
        {
            try
            {
                await _service.ModificarDetalleCompra(idCompra, idDetalle, detalleDto);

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
