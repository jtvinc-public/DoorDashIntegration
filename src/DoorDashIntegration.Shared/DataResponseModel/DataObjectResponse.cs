namespace DoorDashIntegration.Shared.DataResponseModel
{
    public class DataObjectResponse<T>(DataLayerResultType resultType, T result) : DataResponse(resultType)
    {
        public T Result { get; } = result;
    }
}