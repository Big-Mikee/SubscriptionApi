namespace SubscriptionApi.Domain.Entities
{
    public class Service
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ServiceId { get; set; }
        public string PasswordHash { get; set; }
        public int? TokenExpiryHours { get; set; }
    }
}
