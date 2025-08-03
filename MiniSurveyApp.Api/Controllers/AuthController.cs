using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSurveyApp.Data.Interfaces;
using MiniSurveyApp.Data.Models.Entities;
using MiniSurveyApp.Service.Interfaces;

namespace MiniSurveyApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
         
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] User loginData)
        { 
            string token = await _authService.LoginAsync(loginData.Username, loginData.PasswordHash);
            if (token == null)
            {
                return Unauthorized("Invalid credentilsa");
            }
            return Ok(new { Token = token });
        }
         
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] User registerData)
        {
            string token = await _authService.RegisterAsync(registerData.Username, registerData.PasswordHash);
            if (token == null)
            {
                return BadRequest("Registration failed");
            }
            return Ok(new { Token = token });
        }
    }
}
