using System.ComponentModel;

namespace DoorDashIntegration.Domain.Model.WebhookModel
{
    public enum DasherStatus
    {
        [Description("unassigned")]
        Unassigned,

        [Description("accepted")]
        Accepted,

        [Description("enroute_to_pickup")]
        EnrouteToPickup,

        [Description("arrived_at_store")]
        ArrivedAtStore,

        [Description("picked_up")]
        PickedUp,

        [Description("enroute_to_dropoff")]
        EnrouteToDropoff,

        [Description("arrived_at_consumer")]
        ArrivedAtConsumer,

        [Description("dropped_off")]
        DroppedOff,

        [Description("enroute_to_return")]
        EnrouteToReturn,

        [Description("arrived_at_return")]
        ArrivedAtReturn,

        [Description("pending_return")]
        PendingReturn,

        [Description("dropped_off_return")]
        DroppedOffReturn,

        [Description("could_not_deliver")]
        CouldNotDeliver
    }
}
