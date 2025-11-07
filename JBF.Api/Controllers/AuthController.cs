using BCrypt.Net;
using JBF.Api.Models;
using JBF.Application.Base;
using JBF.Application.Interfaces;
using JBF.Domain.Base;
using JBF.Persistence.Base;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ReservaCitasBackend.Modelos;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using LoginRequest = JBF.Api.Models.LoginRequest;

namespace JBF.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsuariosRepository _repository;
        private readonly IConfiguration _configuration;

        public AuthController(IUsuariosRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            // Esta línea ahora funciona porque _repository es un IUsuariosRepository
            // y esa interfaz SÍ TIENE el método.
            var result = await _repository.GetOneByConditionAsync(u => u.Correo == model.Correo);

            if (!result.IsSuccess || result.Data == null)
            {
                return Unauthorized(new { Message = "Correo o contraseña incorrectos." });
            }

            var user = (MUsers)result.Data;

            // 2. 🚨 VERIFICACIÓN DE CONTRASEÑA con HASH (BCrypt.Net)
            // model.Password es ahora la variable correcta que contiene "123456"
            if (string.IsNullOrEmpty(user.PasswordHash) || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                return Unauthorized(new { Message = "Correo o contraseña incorrectos." });
            }

            // 3. Generar y devolver el JWT Token
            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token = token,
                role = user.TipoUsuario,
                email = user.Correo
            });
        }

        // --- Método de Ayuda para Generar JWT ---

        private string GenerateJwtToken(MUsers user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.ID_User.ToString()),
                new Claim(ClaimTypes.Name, user.NombreUsuario),
                new Claim(ClaimTypes.Role, user.TipoUsuario)
            };

            var keyString = _configuration.GetSection("AppSettings:Token").Value
                                ?? throw new InvalidOperationException("La clave 'AppSettings:Token' no está configurada.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

    }
}