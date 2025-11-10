
using Microsoft.AspNetCore.Mvc;
using SubscriptionApi.Domain.Dtos.Login;
using SubscriptionApi.Services.Interface;

namespace SubscriptionApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var response = await _auth.LoginAsync(req.ServiceId, req.Password);

            if (response.StatusCode != StatusCodes.Status200OK)
                return Unauthorized(new { message = response.Message });

            return Ok(response);
        }

    }
}
