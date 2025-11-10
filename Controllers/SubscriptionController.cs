
using Microsoft.AspNetCore.Mvc;
using SubscriptionApi.Domain.Dtos;
using SubscriptionApi.Domain.Dtos.Subscription;
using SubscriptionApi.Services.Interface;

namespace SubscriptionApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly ISubscriptionService _sub;

        public SubscriptionsController(IAuthService auth, ISubscriptionService sub)
        {
            _auth = auth;
            _sub = sub;
        }


        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest req)
        {
            var tokenResult = await _auth.ValidateTokenAsync(req.ServiceId, req.TokenId);

            if (!tokenResult.Data)
                return Unauthorized(new { message = tokenResult.Message });

            var subscriptionResult = await _sub.SubscribeAsync(req.ServiceId, req.PhoneNumber);

            if (subscriptionResult.StatusCode != StatusCodes.Status200OK)
                return BadRequest(new { message = subscriptionResult.Message });

            return Ok(new
            {
                message = subscriptionResult.Message,
                subscriptionId = subscriptionResult.Data
            });
        }


        [HttpPost("unsubscribe")]
        public async Task<IActionResult> Unsubscribe([FromBody] UnsubscribeRequest req)
        {
            var tokenResult = await _auth.ValidateTokenAsync(req.ServiceId, req.TokenId);

            if (!tokenResult.Data)
                return Unauthorized(new { message = tokenResult.Message });

            var unsubscribeResult = await _sub.UnsubscribeAsync(req.ServiceId, req.PhoneNumber);

            if (unsubscribeResult.StatusCode != StatusCodes.Status200OK)
                return BadRequest(new { message = unsubscribeResult.Message });

            return Ok(new
            {
                message = unsubscribeResult.Message,
                subscriptionId = unsubscribeResult.Data
            });
        }


        [HttpGet("status")]
        public async Task<IActionResult> Status([FromQuery] string serviceId, [FromQuery] string tokenId, [FromQuery] string phoneNumber)
        {
            var tokenResult = await _auth.ValidateTokenAsync(serviceId, tokenId);

            if (!tokenResult.Data)
                return Unauthorized(new { message = tokenResult.Message });

            var statusResult = await _sub.GetStatusAsync(serviceId, phoneNumber);

            if (statusResult.StatusCode != StatusCodes.Status200OK)
                return NotFound(new { message = statusResult.Message });

            return Ok(statusResult);
        }


        private async Task<ApiResponse<bool>> ValidateToken(string serviceId, string tokenId)
        {
            return await _auth.ValidateTokenAsync(serviceId, tokenId);
        }
    }
}
