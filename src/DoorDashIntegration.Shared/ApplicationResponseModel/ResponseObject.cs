using System.Collections.Generic;

namespace DoorDashIntegration.Shared.ApplicationResponseModel
{
    public class ResponseObject<T>(T value)
    {
        public IDictionary<string, object> Metadata { get; } = new Dictionary<string, object>();
        public T Value { get; } = Ensure.IsNotNull(value, nameof(value));

        public void AddMetadata(string key, object value)
        {
            Metadata.Add(key, value);
        }
    }
}
