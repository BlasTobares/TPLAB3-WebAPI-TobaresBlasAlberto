using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using TPLAB3_WebApi_TobaresBlasAlberto.Repositorios;
using Microsoft.Extensions.Configuration;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IRepositorioPropietario repo;
        private readonly IConfiguration config;

        public LoginController(IRepositorioPropietario repo, IConfiguration config)
        {
            this.repo = repo;
            this.config = config;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginView login)
        {
            var propietario = repo.ObtenerPorEmail(login.Email);

            if (propietario == null || propietario.Clave != login.Clave)
                return Unauthorized("Usuario o contraseña incorrectos");

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, propietario.Email),
                new Claim("FullName", $"{propietario.Nombre} {propietario.Apellido}"),
                new Claim(ClaimTypes.Role, "Propietario"),
                new Claim("IdPropietario", propietario.IdPropietario.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["TokenAuthentication:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["TokenAuthentication:Issuer"],
                audience: config["TokenAuthentication:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }
    }
}
