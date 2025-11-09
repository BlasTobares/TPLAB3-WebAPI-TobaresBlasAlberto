using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using TPLAB3_WebApi_TobaresBlasAlberto.Repositorios;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class InmueblesController : ControllerBase
    {
        private readonly IRepositorioInmueble repo;

        public InmueblesController(IRepositorioInmueble repo)
        {
            this.repo = repo;
        }

        private int GetPropietarioId()
        {
            var claim = User.FindFirst("IdPropietario");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        // POST: api/inmuebles
        [HttpPost]
        public IActionResult Post([FromBody] Inmueble inmueble)
        {
            if (inmueble == null)
                return BadRequest("Datos del inmueble inválidos.");

            inmueble.Disponible = false; // por defecto deshabilitado
            inmueble.IdPropietario = GetPropietarioId();
            repo.Alta(inmueble);

            return Ok(new
            {
                mensaje = "Inmueble agregado correctamente (por defecto deshabilitado)",
                inmueble
            });
        }

        // GET: api/inmuebles
        [HttpGet]
        public IActionResult Get()
        {
            int id = GetPropietarioId();
            var lista = repo.ObtenerPorPropietario(id);

            if (lista == null || !lista.Any())
                return NotFound("No se encontraron inmuebles para este propietario.");

            return Ok(new
            {
                mensaje = "Lista de inmuebles del propietario autenticado",
                inmuebles = lista
            });
        }

        [HttpPut("{id}/habilitar")]
        public IActionResult Habilitar(int id)
        {
            int idProp = GetPropietarioId();
            var inmueble = repo.ObtenerPorId(id);

            if (inmueble == null || inmueble.IdPropietario != idProp)
                return Unauthorized("No tienes permiso para modificar este inmueble.");

            repo.CambiarDisponibilidad(id, true);
            return Ok("Inmueble habilitado correctamente.");
        }

        [HttpPut("{id}/deshabilitar")]
        public IActionResult Deshabilitar(int id)
        {
            int idProp = GetPropietarioId();
            var inmueble = repo.ObtenerPorId(id);

            if (inmueble == null || inmueble.IdPropietario != idProp)
                return Unauthorized("No tienes permiso para modificar este inmueble.");

            repo.CambiarDisponibilidad(id, false);
            return Ok("Inmueble deshabilitado correctamente.");
        }
    }
}