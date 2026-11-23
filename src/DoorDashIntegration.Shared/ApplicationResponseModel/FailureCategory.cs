using System.ComponentModel;

namespace DoorDashIntegration.Shared.ApplicationResponseModel
{
    public enum FailureCategory
    {
        Unspecified,

        [Description("client_error")]
        ClientInputError,

        [Description("server_error")]
        ServerError,

        [Description("downstream_service_error")]
        InfrastructureError
    }
}