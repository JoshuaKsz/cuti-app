using CutiApp2.DTOs.Auth;
using CutiApp2.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CutiApp2.Controllers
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

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            LoginResponse? result = await _authService.LoginAsync(request);
            if (result == null)
                return Unauthorized(new { status = "error", message = "Email atau password salah." });

            return Ok(result);
        }
    }
}
