using System.Text.Json.Serialization;

namespace DoorDashIntegration.Func.ViewModel.Request
{
    public class VehicleRequest
    {
        [JsonPropertyName("license_plate_number")]
        public string LicensePlateNumber { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }

        [JsonPropertyName("make")]
        public string Make { get; set; }

        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("year")]
        public string Year { get; set; }
    }
}
