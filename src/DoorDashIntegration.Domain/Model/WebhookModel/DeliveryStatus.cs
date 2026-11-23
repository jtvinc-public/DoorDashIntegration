using System.ComponentModel;

namespace DoorDashIntegration.Domain.Model.WebhookModel
{
    public enum DeliveryStatus
    {
        [Description("scheduled")]
        Scheduled,

        [Description("assigned")]
        Assigned,

        [Description("picked_up")]
        PickedUp,

        [Description("delivered")]
        Delivered,

        [Description("pending_return")]
        PendingReturn,

        [Description("returned")]
        Returned,

        [Description("cancelled")]
        Cancelled,

        [Description("could_not_deliver")]
        CouldNotDeliver
    }
}
