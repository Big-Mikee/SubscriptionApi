namespace SubscriptionApi.Domain.Entities
{
    public class Subscription
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ServiceId { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsSubscribed { get; set; }
        public DateTime SubscribedAt { get; set; }
        public DateTime? UnsubscribedAt { get; set; }
    }

}
