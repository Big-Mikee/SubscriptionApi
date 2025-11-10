using Microsoft.EntityFrameworkCore;
using SubscriptionApi.Data;
using SubscriptionApi.Domain.Dtos;
using SubscriptionApi.Domain.Dtos.Login;
using SubscriptionApi.Domain.Entities;
using SubscriptionApi.Services.Interface;

namespace SubscriptionApi.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext db, IConfiguration config)
        {
            _context = db;
            _config = config;
        }


        public async Task<ApiResponse<LoginResponse>> LoginAsync(string serviceId, string password)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == serviceId);

            if (service == null)
                return ApiResponse<LoginResponse>.Failure(StatusCodes.Status404NotFound, "Service not found");

            if (!BCrypt.Net.BCrypt.Verify(password, service.PasswordHash))
                return ApiResponse<LoginResponse>.Failure(StatusCodes.Status401Unauthorized, "Invalid password");

            var now = DateTime.UtcNow;

            var existingToken = await _context.Tokens
                .FirstOrDefaultAsync(t => t.ServiceId == serviceId && t.ExpiresAt > now);

            if (existingToken != null)
            {
                var existingResponse = new LoginResponse
                {
                    TokenId = existingToken.TokenId,
                    ExpiresAt = existingToken.ExpiresAt
                };

                return ApiResponse<LoginResponse>.Success("Existing token retrieved", existingResponse);
            }

            var expiryHours = service.TokenExpiryHours ?? _config.GetValue<int>("TokenSettings:DefaultExpiryHours", 3);

            var newToken = Guid.NewGuid().ToString("N");

            var tokenRecord = new TokenRecord
            {
                ServiceId = serviceId,
                TokenId = newToken,
                ExpiresAt = now.AddHours(expiryHours)
            };

            _context.Tokens.Add(tokenRecord);
            await _context.SaveChangesAsync();

            var response = new LoginResponse
            {
                TokenId = newToken,
                ExpiresAt = tokenRecord.ExpiresAt
            };

            return ApiResponse<LoginResponse>.Success("New token generated", response);
        }

        public async Task<ApiResponse<bool>> ValidateTokenAsync(string serviceId, string tokenId)
        {
            if (string.IsNullOrEmpty(serviceId) || string.IsNullOrEmpty(tokenId))
                return ApiResponse<bool>.Failure(StatusCodes.Status400BadRequest, "ServiceId and TokenId must be provided");

            var now = DateTime.UtcNow;

            var token = await _context.Tokens
                .FirstOrDefaultAsync(x => x.ServiceId == serviceId && x.TokenId == tokenId && x.ExpiresAt > now);

            if (token == null)
                return ApiResponse<bool>.Failure(StatusCodes.Status401Unauthorized, "Invalid or expired token");

            return ApiResponse<bool>.Success("Token is valid", true);
        }
    }

}
