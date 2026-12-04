using GestioneOrdini.BL.Interfaces;
using GestioneOrdini.Models.Dto.Auth;
using GestioneOrdini.Models.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GestioneOrdini.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                var token = await _authService.Register(dto, dto.Role);
                return Ok(new { Token = token });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "Errore interno al server." });
            }
        }



        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var token = _authService.Login(dto.Username, dto.Password); // <--- questo è corretto
            return Ok(new { Token = token });
        }
    }
}