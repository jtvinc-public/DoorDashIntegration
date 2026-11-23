using System.Text.Json.Serialization;

namespace DoorDashIntegration.MessageApi.Models
{
    public class MessageTarget
    {
        [JsonPropertyName("transport")]
        public string Transport { get; set; }

        [JsonPropertyName("destination")]
        public string Destination { get; set; }
    }
}
