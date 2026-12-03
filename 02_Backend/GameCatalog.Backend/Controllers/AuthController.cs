using GameCatalog.Backend.Configuracion;
using GameCatalog.Backend.DTOs;
using GameCatalog.Backend.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GameCatalog.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsuarioOptions _usuarioOptions;

        private readonly JwtOptions _jwtOptions;
        private readonly ITokenService _tokenService;

        public AuthController(
            IOptions<UsuarioOptions> usuarioOptions,
            IOptions<JwtOptions> jwtOptions,
            ITokenService tokenService)
        {
            _usuarioOptions = usuarioOptions.Value;
            _jwtOptions = jwtOptions.Value;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            if (dto.Username != _usuarioOptions.Username ||
                dto.Password != _usuarioOptions.Password)
            {
                return Unauthorized(new
                {
                    mensaje = "Usuario o contraseña incorrectos."
                });
            }

            var token = _tokenService.GenerarToken(dto.Username);

            return Ok(new
            {
                mensaje = "Inicio de sesión correcto.",
                token,
                expiracion = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes)
            });
        }
    }
}