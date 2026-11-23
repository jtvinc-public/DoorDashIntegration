using System.Text.Json.Serialization;

namespace DoorDashIntegration.Func.ViewModel.Response
{
    public class WebhookEventResponse
    {
        [JsonPropertyName("webhook_event_id")]
        public string WebhookEventId { get; set; }

        [JsonPropertyName("event_category")]
        public string EventCategory { get; set; }

        [JsonPropertyName("delivery_id")]
        public string DeliveryId { get; set; }
    }
}
