using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.MessageApi.Models;
using DoorDashIntegration.MessageApi.Models.DynamicData;

namespace DoorDashIntegration.MessageApi.Helpers
{
    public static class MessageHelper
    {
        public static string CreateMessageContent(WebhookEvent webhookEvent)
        {
            var message = new Message
            {
                Targets =
                [
                    new MessageTarget
                    {
                        Transport = "email",
                        Destination = webhookEvent.Delivery?.Customer?.Email?.Value
                    }
                ]
            };

            switch (webhookEvent.EventCategory)
            {
                case EventCategory.DasherPickedUp:
                    message.Profile = "webhook-dasher-picked-up";
                    message.DynamicData = new DasherPickedUp();
                    ((DasherPickedUp)message.DynamicData).FirstName = webhookEvent.Delivery?.Customer?.FirstName?.Value;
                    break;
                case EventCategory.DasherDroppedOffReturn:
                    message.Profile = "webhook-dasher-droppedoff-return";
                    message.DynamicData = new DasherDroppedOffReturn();
                    ((DasherDroppedOffReturn)message.DynamicData).FirstName = webhookEvent.Delivery?.Customer?.FirstName?.Value;
                    ((DasherDroppedOffReturn)message.DynamicData).OrderNumber = webhookEvent.Delivery?.ExternalDeliveryId?.Value;
                    break;
                case EventCategory.DasherDroppedOff:
                    message.Profile = "webhook-dasher-droppedoff";
                    message.DynamicData = new DasherDroppedOff();
                    ((DasherDroppedOff)message.DynamicData).FirstName = webhookEvent.Delivery?.Customer?.FirstName?.Value;
                    break;
                default:
                    throw new ArgumentException($"Event category {webhookEvent.EventCategory} does not match what is configured to POST to the Message API.");
            }

            return $"[{JsonSerializer.Serialize(message)}]";
        }

        public static Exception MapResponseToException(HttpResponseMessage response, string dataKey = "message_api_error")
        {
            if (response.IsSuccessStatusCode) return null;

            var json = response.Content.ReadAsStringAsync().Result;

            try
            {
                var result = JsonSerializer.Deserialize<MessageResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                var errors = result.Errors.Aggregate(string.Empty, (current, error) => current + error.Message + "; ");
                var ex = new Exception($"Message API StatusCode: {result.Code}, Messages: {errors}");
                ex.Data.Add(dataKey, result);
                return ex;
            }
            catch
            {
                return new Exception(json);
            }
        }
    }
}
