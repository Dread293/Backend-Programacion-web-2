using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Modules
{
    [Authorize(Roles = "Administrador")]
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
        public async Task<ActionResult<CompraResponseDto>> CrearCompra(CompraCreateDto compraDto)
        {
            try
            {
                if (!int.TryParse(User.FindFirstValue("sub"), out var usuarioId))
                    return Unauthorized(new { mensaje = "Token inválido." });

                var compra = await _service.CrearCompra(compraDto, usuarioId);

                return CreatedAtAction(
                    nameof(ObtenerCompra),
                    new { idCompra = compra.CompraId },
                    compra);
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
        public async Task<ActionResult<List<CompraResponseDto>>> ObtenerCompras()
        {
            var compras = await _service.ObtenerCompras();

            return Ok(compras);
        }

        [HttpGet("{idCompra:int}")]
        public async Task<ActionResult<CompraResponseDto>> ObtenerCompra(int idCompra)
        {
            try
            {
                var compra = await _service.ObtenerCompra(idCompra);

                return Ok(compra);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }

        [HttpPatch("{idCompra:int}")]
        public async Task<ActionResult<CompraResponseDto>> ModificarCompra(int idCompra, CompraModifyDto compraDto)
        {
            try
            {
                var compra = await _service.ModificarCompra(idCompra, compraDto);

                return Ok(compra);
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

        [HttpPatch("{idCompra:int}/detalles/{idDetalle:int}")]
        public async Task<ActionResult<CompraResponseDto>> ModificarDetalleCompra(int idCompra, int idDetalle, DetalleCompraModifyDto detalleDto)
        {
            try
            {
                var compra = await _service.ModificarDetalleCompra(idCompra, idDetalle, detalleDto);

                return Ok(compra);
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
    }
}
