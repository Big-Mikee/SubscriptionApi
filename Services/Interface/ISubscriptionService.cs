using SubscriptionApi.Domain.Dtos;
using SubscriptionApi.Domain.Dtos.Subscription;

namespace SubscriptionApi.Services.Interface
{
    public interface ISubscriptionService
    {
        Task<ApiResponse<string>> SubscribeAsync(string serviceId, string phoneNumber);
        Task<ApiResponse<string>> UnsubscribeAsync(string serviceId, string phoneNumber);
        Task<ApiResponse<StatusResponse>> GetStatusAsync(string serviceId, string phoneNumber);
    }

}
