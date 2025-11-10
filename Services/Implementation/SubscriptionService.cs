using Microsoft.EntityFrameworkCore;
using SubscriptionApi.Data;
using SubscriptionApi.Domain.Dtos;
using SubscriptionApi.Domain.Dtos.Subscription;
using SubscriptionApi.Domain.Entities;
using SubscriptionApi.Services.Interface;

namespace SubscriptionApi.Services.Implementation
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly AppDbContext _context;
        public SubscriptionService(AppDbContext context)
        {
            _context = context;
        }

        private string NormalizePhone(string phone) => phone.Trim();

        public async Task<ApiResponse<string>> SubscribeAsync(string serviceId, string phoneNumber)
        {
            var normalizedPhoneNumber = NormalizePhone(phoneNumber);

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.ServiceId == serviceId && s.PhoneNumber == normalizedPhoneNumber);

            var now = DateTime.UtcNow;

            if (subscription == null)
            {
                subscription = new Subscription
                {
                    ServiceId = serviceId,
                    PhoneNumber = normalizedPhoneNumber,
                    IsSubscribed = true,
                    SubscribedAt = now,
                    UnsubscribedAt = null
                };

                _context.Subscriptions.Add(subscription);
                await _context.SaveChangesAsync();

                return ApiResponse<string>.Success("User is subscribed", subscription.Id);
            }
            else if (!subscription.IsSubscribed)
            {
                subscription.IsSubscribed = true;
                subscription.SubscribedAt = now;
                subscription.UnsubscribedAt = null;

                await _context.SaveChangesAsync();

                return ApiResponse<string>.Success("User is subscribed", subscription.Id);
            }
            else
            {
                return ApiResponse<string>.Failure(StatusCodes.Status400BadRequest, "User is already subscribed");
            }
        }

        public async Task<ApiResponse<string>> UnsubscribeAsync(string serviceId, string phoneNumber)
        {
            var normalizedPhoneNumber = NormalizePhone(phoneNumber);

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.ServiceId == serviceId && s.PhoneNumber == normalizedPhoneNumber);

            if (subscription == null)
                return ApiResponse<string>.Failure(StatusCodes.Status404NotFound, "User is not subscribed");

            if (!subscription.IsSubscribed)
                return ApiResponse<string>.Failure(StatusCodes.Status400BadRequest, "User is already unsubscribed");

            subscription.IsSubscribed = false;
            subscription.UnsubscribedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return ApiResponse<string>.Success("User has been unsubscribed", subscription.Id);
        }

        public async Task<ApiResponse<StatusResponse>> GetStatusAsync(string serviceId, string phoneNumber)
        {
            var normalizedPhoneNumber = NormalizePhone(phoneNumber);

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.ServiceId == serviceId && s.PhoneNumber == normalizedPhoneNumber);

            if (subscription == null)
                return ApiResponse<StatusResponse>.Failure(StatusCodes.Status404NotFound, "Subscription not found");

            var status = new StatusResponse
            {
                IsSubscribed = subscription.IsSubscribed,
                SubscribedAt = subscription.SubscribedAt,
                UnsubscribedAt = subscription.UnsubscribedAt
            };

            return ApiResponse<StatusResponse>.Success("Subscription status retrieved", status);
        }
    }
}
