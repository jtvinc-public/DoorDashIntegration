using System.Text.Json.Serialization;

namespace DoorDashIntegration.Func.ViewModel.Request
{
    public class LocationRequest
    {
        [JsonPropertyName("lat")]
        public string Lat { get; set; }

        [JsonPropertyName("lng")]
        public string Lng { get; set; }
    }
}
