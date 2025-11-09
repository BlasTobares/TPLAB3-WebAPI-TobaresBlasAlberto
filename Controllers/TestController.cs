using Microsoft.AspNetCore.Mvc;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("✅ API funcionando correctamente en http://localhost:5099/api/test");
    }
}
