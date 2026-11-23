namespace DoorDashIntegration.Shared.DataResponseModel
{
    public abstract class DataResponse(DataLayerResultType resultType)
    {
        public DataLayerResultType ResultType { get; private set; } = resultType;
        public DataLayerError? Error { get; private set; }

        public void SetError(DataLayerError error)
        {
            Error = Ensure.IsNotNull(error, nameof(error));
            ResultType = DataLayerResultType.Faulted;
        }
    }
}
