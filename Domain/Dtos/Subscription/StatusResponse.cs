namespace SubscriptionApi.Domain.Dtos.Subscription
{
    public class StatusResponse
    {
        public bool IsSubscribed { get; set; }
        public DateTime SubscribedAt { get; set; }
        public DateTime? UnsubscribedAt { get; set; }
    }


}
