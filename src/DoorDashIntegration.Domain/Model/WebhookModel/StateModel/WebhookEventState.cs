using System;
using DoorDashIntegration.Domain.Common;

namespace DoorDashIntegration.Domain.Model.WebhookModel.StateModel
{
    public class WebhookEventState(Identifier entityId) : EntityState(entityId)
    {
        public string? WebhookEventId { get; set; }
        public string? EventCategory { get; set; }
        public Delivery? Delivery { get; set; }
        public DateTimeOffset Created { get; set; }
        public DateTimeOffset LastModified { get; set; }
        public object? EventData { get; set; }
    }
}
