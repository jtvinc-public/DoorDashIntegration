using System.Text.Json.Serialization;

namespace DoorDashIntegration.Func.ViewModel.Request
{
    public class DeliveryRequest
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("dasher_status")]
        public string DasherStatus { get; set; }

        [JsonPropertyName("quoted_delivery_time")]
        public string QuotedDeliveryTime { get; set; }

        [JsonPropertyName("fee")]
        public string Fee { get; set; }

        [JsonPropertyName("rating")]
        public string Rating { get; set; }

        [JsonPropertyName("pickup_window_start_time")]
        public string PickupWindowStartTime { get; set; }

        [JsonPropertyName("pickup_window_end_time")]
        public string PickupWindowEndTime { get; set; }

        [JsonPropertyName("delivery_window_start_time")]
        public string DeliveryWindowStartTime { get; set; }

        [JsonPropertyName("delivery_window_end_time")]
        public string DeliveryWindowEndTime { get; set; }

        [JsonPropertyName("actual_pickup_time")]
        public string ActualPickupTime { get; set; }

        [JsonPropertyName("quoted_pickup_time")]
        public string QuotedPickupTime { get; set; }

        [JsonPropertyName("estimated_pickup_time")]
        public string EstimatedPickupTime { get; set; }

        [JsonPropertyName("estimated_delivery_time")]
        public string EstimatedDeliveryTime { get; set; }

        [JsonPropertyName("dropoff_address")]
        public DropoffAddressRequest DropoffAddress { get; set; }

        [JsonPropertyName("external_delivery_id")]
        public string ExternalDeliveryId { get; set; }

        [JsonPropertyName("actual_delivery_time")]
        public string ActualDeliveryTime { get; set; }

        [JsonPropertyName("tip")]
        public string Tip { get; set; }

        [JsonPropertyName("signature_required")]
        public string SignatureRequired { get; set; }

        [JsonPropertyName("signature_image_url")]
        public string SignatureImageUrl { get; set; }

        [JsonPropertyName("delivery_tracking_url")]
        public string DeliveryTrackingUrl { get; set; }

        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("dropoff_instructions")]
        public string DropoffInstructions { get; set; }

        [JsonPropertyName("pickup_address")]
        public PickupAddressRequest PickupAddress { get; set; }

        [JsonPropertyName("dasher")]
        public DasherRequest Dasher { get; set; }

        [JsonPropertyName("order_value")]
        public string OrderValue { get; set; }

        [JsonPropertyName("pickup_instructions")]
        public string PickupInstructions { get; set; }

        [JsonPropertyName("customer")]
        public CustomerRequest Customer { get; set; }
    }
}
