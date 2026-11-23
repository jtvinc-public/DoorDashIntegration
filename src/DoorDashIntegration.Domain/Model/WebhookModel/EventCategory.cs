using System.ComponentModel;

namespace DoorDashIntegration.Domain.Model.WebhookModel
{
    public enum EventCategory
    {
        [Description("delivery_created")]
        DeliveryCreated,

        [Description("dasher_confirmed")]
        DasherConfirmed,

        [Description("driver_batched")]
        DriverBatched,

        [Description("dasher_enroute_to_pickup")]
        DasherEnrouteToPickup,

        [Description("dasher_confirmed_store_arrival")]
        DasherConfirmedStoreArrival,

        [Description("dasher_picked_up")]
        DasherPickedUp,

        [Description("dasher_enroute_to_dropoff")]
        DasherEnrouteToDropoff,

        [Description("dasher_confirmed_consumer_arrival")]
        DasherConfirmedConsumerArrival,

        [Description("dasher_dropped_off")]
        DasherDroppedOff,

        [Description("delivery_pending_return")]
        DeliveryPendingReturn,

        [Description("dasher_enroute_to_return")]
        DasherEnrouteToReturn,

        [Description("dasher_confirmed_return_arrival")]
        DasherConfirmedReturnArrival,

        [Description("dasher_dropped_off_return")]
        DasherDroppedOffReturn,

        [Description("delivery_cancelled")]
        DeliveryCancelled,

        [Description("delivery_attempted")]
        DeliveryAttempted
    }
}
