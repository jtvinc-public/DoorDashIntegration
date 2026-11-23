using DoorDashIntegration.Application.ManageWebhookEvents.Commands;
using DoorDashIntegration.Domain.Model;
using Xunit;

namespace DoorDashIntegration.Application.Tests
{
    public class WebhookEventCommandTests
    {
        [Theory]
        [InlineData(null, null, null, null)]
        public void Can_Create_WebhookEventCommand_With_Null_Values(string eventCategory, Delivery delivery, object eventData, string createdAt)
        {
            var command = new WebhookEventCommand(eventCategory, delivery, eventData, createdAt);

            Assert.NotNull(command);
        }
    }
}
