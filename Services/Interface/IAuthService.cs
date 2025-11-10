using SubscriptionApi.Domain.Dtos;
using SubscriptionApi.Domain.Dtos.Login;

namespace SubscriptionApi.Services.Interface
{
    public interface IAuthService
    {
        Task<ApiResponse<LoginResponse>> LoginAsync(string serviceId, string password);
        Task<ApiResponse<bool>> ValidateTokenAsync(string serviceId, string tokenId);
    }

}
