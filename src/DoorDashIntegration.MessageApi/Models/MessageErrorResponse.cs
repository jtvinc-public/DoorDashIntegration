using System.Text.Json.Serialization;

namespace DoorDashIntegration.MessageApi.Models
{
    public class MessageErrorResponse
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
