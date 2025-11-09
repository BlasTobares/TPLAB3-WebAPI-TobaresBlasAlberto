using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using TPLAB3_WebApi_TobaresBlasAlberto.Repositorios;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class PagosController : ControllerBase
    {
        private readonly IRepositorioPago repo;

        public PagosController(IRepositorioPago repo)
        {
            this.repo = repo;
        }

        // GET: api/pagos/porContrato/1
        [HttpGet("porContrato/{idContrato}")]
        public IActionResult GetPorContrato(int idContrato)
        {
            var lista = repo.ObtenerPorContrato(idContrato);
            return Ok(new { mensaje = "Pagos del contrato", pagos = lista });
        }

        // POST: api/pagos
        [HttpPost]
        public IActionResult Post([FromBody] Pago pago)
        {
            if (pago == null)
                return BadRequest("Datos del pago inválidos.");

            pago.Estado = false; // 🔹 Por defecto: pendiente
            repo.Alta(pago);
            return Ok(new { mensaje = "Pago registrado correctamente", pago });
        }

        // PUT: api/pagos/{id}/pagar
        [HttpPut("{id}/pagar")]
        public IActionResult Pagar(int id)
        {
            var pago = repo.ObtenerPorId(id);
            if (pago == null)
                return NotFound("Pago no encontrado.");

            pago.Estado = true;
            repo.Actualizar(pago);

            return Ok(new { mensaje = "Pago marcado como pagado correctamente", pago });
        }
    }
}


