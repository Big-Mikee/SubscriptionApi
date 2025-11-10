namespace SubscriptionApi.Domain.Entities
{
    public class TokenRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ServiceId { get; set; }
        public string TokenId { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
