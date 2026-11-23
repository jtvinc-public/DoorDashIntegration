using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DoorDashIntegration.MessageApi.Models
{
    public class Message
    {
        [JsonPropertyName("profile")]
        public string Profile { get; set; }

        [JsonPropertyName("targets")]
        public List<MessageTarget> Targets { get; set; }

        [JsonPropertyName("dynamicData")]
        public object DynamicData { get; set; }
    }
}
