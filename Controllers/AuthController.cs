using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using TPLAB3_WebApi_TobaresBlasAlberto.Repositorios;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration config;
        private readonly IRepositorioPropietario repo;

        public AuthController(IConfiguration config, IRepositorioPropietario repo)
        {
            this.config = config;
            this.repo = repo;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromForm] string email, [FromForm] string clave)
        {
            var propietario = repo.ObtenerPorEmail(email);

            if (propietario == null || propietario.Clave != clave)
            {
                return Unauthorized("Email o contraseña incorrectos");
            }

            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(config["TokenAuthentication:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, propietario.Email),
                new Claim("IdPropietario", propietario.IdPropietario.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: config["TokenAuthentication:Issuer"],
                audience: config["TokenAuthentication:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                propietario = new
                {
                    propietario.IdPropietario,
                    propietario.Nombre,
                    propietario.Apellido,
                    propietario.Email
                }
            });
        }
    }
}




























/*using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;

namespace TuProyectoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login([FromForm] string usuario, [FromForm] string clave)
    {
        // 🔹 Simulación (reemplazar por DB)
        if (usuario == "demo@mail.com" && clave == "123")
        {
            var propietario = new Propietario { IdPropietario = 1, Email = usuario, Nombre = "Demo" };
            var token = GenerateJwtToken(propietario);
            return Ok(new { token });
        }
        return Unauthorized("Credenciales inválidas");
    }

    private string GenerateJwtToken(Propietario p)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, p.IdPropietario.ToString()),
            new Claim(ClaimTypes.Email, p.Email ?? ""),
            new Claim("nombre", p.Nombre ?? "")
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpireMinutes"])),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
*/