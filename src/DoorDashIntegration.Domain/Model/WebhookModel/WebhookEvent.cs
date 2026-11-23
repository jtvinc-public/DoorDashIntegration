using System;
using DoorDashIntegration.Domain.Common;
using DoorDashIntegration.Domain.Model.WebhookModel.StateModel;
using DoorDashIntegration.Shared;

namespace DoorDashIntegration.Domain.Model.WebhookModel
{
    public partial class WebhookEvent : AggregateRoot<WebhookEventState>
    {
        public EventCategory EventCategory { get; set; }
        public Delivery? Delivery { get; set; }
        public DateTimeOffset Created { get; set; }
        public DateTimeOffset LastModified { get; set; }
        public object? EventData { get; set; }
        private WebhookEvent(Identifier id) : base(id) { }
        public static WebhookEvent Create(EventCategory category, Delivery delivery, object data, DateTimeOffset created)
        {
            var deliveryValue = Ensure.IsNotNull(delivery, nameof(delivery));

            var webhookEvent = new WebhookEvent(WebhookEventId.NewId())
            {
                EventCategory = category,
                Delivery = deliveryValue,
                EventData = data,
                Created = created,
                LastModified = DateTimeOffset.UtcNow
            };

            return webhookEvent;
        }
        public static WebhookEvent Create(string id)
        {
            var webhookEvent = new WebhookEvent(id ?? WebhookEventId.NewId())
            {
                EventCategory = EventCategory.DeliveryCreated,
                Created = DateTimeOffset.UtcNow,
                LastModified = DateTimeOffset.UtcNow,
            };

            return webhookEvent;
        }
        public void SetDelivery(Delivery delivery)
        {
            Delivery = delivery;
            Update();
        }

        public void SetEventData(object data)
        {
            EventData = data;
            Update();
        }

        private void Update()
        {
            LastModified = DateTimeOffset.UtcNow;
        }
    }
}
