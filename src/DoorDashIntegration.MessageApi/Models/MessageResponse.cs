using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DoorDashIntegration.MessageApi.Models
{
    public class MessageResponse
    {
        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("errors")]
        public List<MessageErrorResponse> Errors { get; set; }
    }
}
