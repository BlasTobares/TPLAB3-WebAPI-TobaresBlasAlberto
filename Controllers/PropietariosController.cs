using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using TPLAB3_WebApi_TobaresBlasAlberto.Repositorios;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class PropietariosController : ControllerBase
    {
        private readonly IRepositorioPropietario repo;

        public PropietariosController(IRepositorioPropietario repo)
        {
            this.repo = repo;
        }

        // Obtener el ID del propietario desde el token JWT
        private int GetPropietarioId()
        {
            var claim = User.FindFirst("IdPropietario");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        // GET: api/propietarios/perfil
        [HttpGet("perfil")]
        public IActionResult Perfil()
        {
            try
            {
                int id = GetPropietarioId();
                var propietario = repo.ObtenerPorId(id);

                if (propietario == null)
                    return NotFound("No se encontró el propietario.");

                propietario.Clave = string.Empty;

                return Ok(propietario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = "Error al obtener perfil", error = ex.Message });
            }
        }

        // PUT: api/propietarios/editar
        [HttpPut("editar")]
        public IActionResult Editar([FromBody] object datos)
        {
            int id = GetPropietarioId();
            var propietario = repo.ObtenerPorId(id);

            if (propietario == null)
                return NotFound();

            var json = System.Text.Json.JsonDocument.Parse(datos.ToString());
            var root = json.RootElement;

            if (root.TryGetProperty("nombre", out var nombre))
                propietario.Nombre = nombre.GetString();

            if (root.TryGetProperty("apellido", out var apellido))
                propietario.Apellido = apellido.GetString();

            if (root.TryGetProperty("telefono", out var telefono))
                propietario.Telefono = telefono.GetString();

            if (root.TryGetProperty("email", out var email))
                propietario.Email = email.GetString();

            repo.Modificar(propietario);

            return Ok(new
            {
                mensaje = "Perfil actualizado correctamente",
                propietario
            });
        }

        // PUT: api/propietarios/cambiarClave
        [HttpPut("cambiarClave")]
public IActionResult CambiarClave([FromBody] JsonElement datos)
{
    int id = GetPropietarioId();
    var propietario = repo.ObtenerPorId(id);
    if (propietario == null)
        return NotFound("Propietario no encontrado.");

    var claveActual = datos.GetProperty("claveActual").GetString();
    var nuevaClave = datos.GetProperty("claveNueva").GetString();

    if (propietario.Clave != claveActual)
        return BadRequest("La clave actual no coincide.");

    propietario.Clave = nuevaClave;
    repo.Modificar(propietario);

    return Ok("Clave actualizada correctamente");
}

        public class CambioClaveRequest
        {
            public string ClaveActual { get; set; }
            public string NuevaClave { get; set; }
        }
    }
}
