using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DoorDashIntegration.Shared.ServiceResponseModel
{
    public class ViewModelResult
    {
        [JsonPropertyName("metadata")]
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();

        [JsonPropertyName("errors")]
        public List<PartialServiceError> Errors { get; set; } = new List<PartialServiceError>();

        [JsonPropertyName("isPartialSuccess")]
        public bool IsPartialSuccess { get; set; }
    }

    public class ViewModelResult<T> : ViewModelResult
    {
        [JsonPropertyName("result")]
        public T Result { get; set; }
        public ViewModelResult(T result) => Result = result;
    }
}