
using DoorDashIntegration.Domain.Model;

namespace DoorDashIntegration.Application.ManageWebhookEvents.Commands
{
    public class WebhookEventCommand(string eventCategory, Delivery delivery, object eventData, string created)
    {
        public string EventCategory { get; } = eventCategory;

        public Delivery Delivery { get; } = delivery;

        public object EventData { get; } = eventData;

        public string CreatedAt { get; } = created;
    }
}
