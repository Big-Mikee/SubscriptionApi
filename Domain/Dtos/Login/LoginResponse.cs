namespace SubscriptionApi.Domain.Dtos.Login
{
    public class LoginResponse
    {
        public string TokenId { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
