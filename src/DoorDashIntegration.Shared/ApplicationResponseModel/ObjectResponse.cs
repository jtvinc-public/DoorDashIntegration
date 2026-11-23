using System;
using System.Collections.Generic;

namespace DoorDashIntegration.Shared.ApplicationResponseModel
{
    public abstract class ObjectResponse
    {
        public ApplicationResult ResultType { get; set; }
        public ApplicationError? Error { get; protected set; }
        public Dictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
        public void AddMetadata(string key, object value) => Metadata.Add(key, value);
    }
    public class ObjectResponse<T> : ObjectResponse
    {
        public ResponseObject<T>? Result { get; set; }
        public ObjectResponse(ResponseObject<T> result)
        {
            Result = Ensure.IsNotNull(result, nameof(result));
        }
        public ObjectResponse(T result, ApplicationResult resultType = ApplicationResult.Ok,
            Action<ResponseObject<T>>? callback = null)
        {
            ResultType = resultType;
            Result = new ResponseObject<T>(result);
            callback?.Invoke(Result);
        }
        public ObjectResponse(ApplicationError error)
        {
            ResultType = ApplicationResult.Faulted;
            Error = error;
        }
    }
}
