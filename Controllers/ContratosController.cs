using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using TPLAB3_WebApi_TobaresBlasAlberto.Repositorios;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class ContratosController : ControllerBase
    {
        private readonly IRepositorioContrato repo;

        public ContratosController(IRepositorioContrato repo)
        {
            this.repo = repo;
        }

        private int GetPropietarioId()
        {
            return int.Parse(User.FindFirst("IdPropietario").Value);
        }

        // GET: api/contratos/porInmueble/5
        [HttpGet("porInmueble/{idInmueble}")]
        public IActionResult GetPorInmueble(int idInmueble)
        {
            var contrato = repo.ObtenerPorInmueble(idInmueble);
            return contrato != null
                ? Ok(new { mensaje = "Contrato activo del inmueble", contrato })
                : NotFound("No se encontró contrato activo para este inmueble.");
        }

        // GET: api/contratos/misContratos
        [HttpGet("misContratos")]
        public IActionResult GetMisContratos()
        {
            int idPropietario = GetPropietarioId();
            var lista = repo.ObtenerPorPropietario(idPropietario);
            return Ok(new { mensaje = "Contratos del propietario autenticado", contratos = lista });
        }

        // POST: api/contratos
        [HttpPost]
        public IActionResult CrearContrato([FromBody] Contrato contrato)
        {
            if (contrato == null)
                return BadRequest("Los datos del contrato son inválidos.");

            if (contrato.IdInquilino == 0 || contrato.IdInmueble == 0)
                return BadRequest("Debe indicar un inquilino y un inmueble válidos.");

            contrato.Estado = true;
            repo.Alta(contrato);
            return Ok(new { mensaje = "Contrato creado correctamente", contrato });
        }

        // PUT: api/contratos/finalizar/3
        [HttpPut("finalizar/{id}")]
        public IActionResult Finalizar(int id)
        {
            var ok = repo.Finalizar(id);
            return ok
                ? Ok(new { mensaje = "Contrato finalizado correctamente." })
                : NotFound("No se encontró el contrato o ya estaba finalizado.");
        }
    }
}


