using Microsoft.AspNetCore.Mvc;
using Sample_Coursera_Project_01.Models;
using Sample_Coursera_Project_01.Services;

namespace Sample_Coursera_Project_01.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            if (request.Username == "admin" && request.Password == "admin123")
            {
                var token = _jwtService.GenerateToken("admin", "Admin");
                return Ok(new { token });
            }

            return Unauthorized();
        }
    }
}