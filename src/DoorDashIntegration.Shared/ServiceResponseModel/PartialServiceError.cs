using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DoorDashIntegration.Shared.ServiceResponseModel
{
    public class PartialServiceError
    {
        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;


        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;


        [JsonPropertyName("trace")]
        public List<PartialServiceError> Trace { get; set; } = new List<PartialServiceError>();
    }

    public class StandardServiceError
    {

        [JsonPropertyName("code")]
        public int Code { get; set; }


        [JsonPropertyName("errors")]
        public List<ServiceErrorEntry> Errors { get; set; } = new List<ServiceErrorEntry>();
    }

    public class ServiceErrorEntry
    {

        [JsonPropertyName("key")]
        public string Key { get; set; } = string.Empty;


        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }
}