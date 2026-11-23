using System;
using DoorDashIntegration.Domain.Model;
using DoorDashIntegration.Domain.Model.WebhookModel;
using Xunit;

namespace DoorDashIntegration.Domain.Tests
{
    public class WhenCreatingWebhookEvent
    {
        [Fact]
        public void Can_Create_WebhookEvent()
        {
            var webhookEvent = WebhookEvent.Create(EventCategory.DasherDroppedOff, new Delivery(), new object(), DateTimeOffset.UtcNow);

            Assert.NotNull(webhookEvent);
        }

        [Fact]
        public void Can_Update_WebhookEvent_Delivery()
        {
            var webhookEvent = WebhookEvent.Create(EventCategory.DasherDroppedOff, new Delivery(), new object(), DateTimeOffset.UtcNow);
            webhookEvent.SetDelivery(new Delivery{ Dasher = new Dasher{ DasherId = "1234"}});

            Assert.Equal("1234", webhookEvent.Delivery.Dasher.DasherId.Value);
        }

        [Fact]
        public void Can_Update_WebhookEvent_EventData()
        {
            var webhookEvent = WebhookEvent.Create(EventCategory.DasherDroppedOff, new Delivery(), null, DateTimeOffset.UtcNow);
            var key = "firstName";
            var value = "FirtName";
            webhookEvent.SetEventData($"{key}{value}");

            Assert.NotNull(webhookEvent.EventData);
        }

        [Theory]
        [InlineData(null)]
        public void Create_NullDeliveryData_Throws(Delivery delivery)
        {
            var exception = Assert.Throws<ArgumentNullException>(() => WebhookEvent.Create(EventCategory.DasherDroppedOff, delivery,null, DateTimeOffset.UtcNow ));

            Assert.NotNull(exception);
        }
    }
}
