using System;
using DoorDashIntegration.Domain.Model;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Domain.Model.WebhookModel.StateModel;
using DoorDashIntegration.Shared.Extensions;
using Xunit;

namespace DoorDashIntegration.Domain.Tests
{
    public class WhenRestoringWebhookEvent
    {
        private static readonly WebhookEventId Id = WebhookEventId.NewId();
        private static readonly WebhookEventState WebhookEventStateData = new WebhookEventState(Id)
        {
            WebhookEventId = Id,
            EventCategory = EventCategory.DasherDroppedOff.GetDescription(),
            Delivery = new Delivery(),
            EventData = null,
            Created = new DateTimeOffset(new DateTime(2020, 2, 28, 9, 0, 0)).UtcDateTime,
            LastModified = new DateTimeOffset(new DateTime(2020, 2, 28, 9, 0, 5)).UtcDateTime
        };

        [Fact]
        public void Can_Restore_State()
        {
            var callback = WebhookEvent.Create(EventCategory.DasherDroppedOff, new Delivery(), null!, new DateTimeOffset(new DateTime(2020, 2, 28, 9, 0, 0)).UtcDateTime);
            callback.LoadState(WebhookEventStateData);

            Assert.True(callback.Id.Value == Id.Value);

        }
    }
}
