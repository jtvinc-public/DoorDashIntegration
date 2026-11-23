using System;
using DoorDashIntegration.Domain.Common;

namespace DoorDashIntegration.Domain.Model.WebhookModel
{
    public class WebhookEventId : Identifier
    {
        protected WebhookEventId(string value) : base(value)
        {
        }

        public static WebhookEventId NewId() => new WebhookEventId(Guid.NewGuid().ToString("N"));

        public static implicit operator string(WebhookEventId id) => id.Value;
        public static implicit operator WebhookEventId(string id) => new WebhookEventId(id);
    }
}
