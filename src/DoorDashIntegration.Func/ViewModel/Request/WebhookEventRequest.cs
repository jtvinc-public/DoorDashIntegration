using System.Text.Json.Serialization;

namespace DoorDashIntegration.Func.ViewModel.Request
{
    public class WebhookEventRequest
    {
        [JsonPropertyName("event_category")]
        public string EventCategory { get; set; }

        [JsonPropertyName("delivery")]
        public DeliveryRequest Delivery { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("event_data")]
        public dynamic EventData { get; set; }

    }
}
