using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using DoorDashIntegration.Domain.Model;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.MessageApi.Helpers;
using DoorDashIntegration.MessageApi.Models;
using DoorDashIntegration.Shared.Extensions;
using Xunit;

namespace DoorDashIntegration.MessageApi.Tests
{
    public class MessageHelperTests
    {
        public MessageHelperTests()
        {
        }

        [Theory]
        [InlineData("dasher_dropped_off", "delivered", "dropped_off")]
        [InlineData("dasher_dropped_off_return", "returned", "dropped_off_return")]
        [InlineData("dasher_picked_up", "picked_up", "picked_up")]
        public void CanCreate_MessageContent_For_ConfiguredEventCategory(string eventCategory, string deliveryStatus, string dasherStatus)
        {
            var callback = WebhookEvent.Create(eventCategory.GetValueFromDescription<EventCategory>(),
                new Delivery()
                {
                    Customer = new Customer { Email = "jtvdev1@gmail.com", FirstName = "FirtName", LastName = "LastName", PhoneNumber = "6026384090" },
                    Dasher = new Dasher { DasherId = "12345", Location = new Location(), Vehicle = new Vehicle() },
                    DasherStatus = dasherStatus.GetValueFromDescription<DasherStatus>(),
                    Status = deliveryStatus.GetValueFromDescription<DeliveryStatus>(),
                    DropoffAddress = new DropoffAddress(),
                    PickupAddress = new PickupAddress()
                }, null, DateTimeOffset.UtcNow);

            var content = MessageHelper.CreateMessageContent(callback);
            var message = JsonSerializer.Deserialize<object>(content);

            Assert.NotNull(message);
        }

        [Theory]
        [InlineData("delivery_created", "scheduled", "unassigned")]
        [InlineData("driver_batched", "assigned", "accepted")]
        public void Create_MessageContent_For_NonConfiguredEventCategory_Throws(string eventCategory, string deliveryStatus, string dasherStatus)
        {
            var callback = WebhookEvent.Create(eventCategory.GetValueFromDescription<EventCategory>(),
                new Delivery()
                {
                    Customer = new Customer { Email = "jtvdev1@gmail.com", FirstName = "FirtName", LastName = "LastName", PhoneNumber = "6026384090" },
                    Dasher = new Dasher { DasherId = "12345", Location = new Location(), Vehicle = new Vehicle() },
                    DasherStatus = dasherStatus.GetValueFromDescription<DasherStatus>(),
                    Status = deliveryStatus.GetValueFromDescription<DeliveryStatus>(),
                    DropoffAddress = new DropoffAddress(),
                    PickupAddress = new PickupAddress()
                }, null, DateTimeOffset.UtcNow);

            var exception = Assert.Throws<ArgumentException>(() => MessageHelper.CreateMessageContent(callback));

            Assert.NotNull(exception);
        }

        [Fact]
        public void CanCreate_Exception_From_MessageApiErrorResponse()
        {
            var content = System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new MessageErrorResponse() { Key = "error", Message = "Mock Error" }));
            var message = new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new ByteArrayContent(content) };

            var exception = MessageHelper.MapResponseToException(message);

            Assert.NotNull(exception);
        }

        [Fact]
        public void CanNotCreate_Exception_From_MessageApiSuccessResponse()
        {
            var message = new HttpResponseMessage(HttpStatusCode.OK);

            var exception = MessageHelper.MapResponseToException(message);

            Assert.Null(exception);
        }
    }
}
