using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using TPLAB3_WebApi_TobaresBlasAlberto.Repositorios;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class InquilinosController : ControllerBase
    {
        private readonly IRepositorioInquilino repo;

        public InquilinosController(IRepositorioInquilino repo)
        {
            this.repo = repo;
        }

        [HttpPost]
        public IActionResult Post([FromBody] Inquilino inquilino)
        {
            repo.Alta(inquilino);
            return Ok(new { mensaje = "Inquilino agregado correctamente", inquilino });
        }

        [HttpGet]
        public IActionResult Get()
        {
            var lista = repo.ObtenerTodos();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var inquilino = repo.ObtenerPorId(id);
            return inquilino != null ? Ok(inquilino) : NotFound();
        }
    }
}
