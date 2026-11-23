using DoorDashIntegration.Domain.Model.WebhookModel.StateModel;
using DoorDashIntegration.Shared.Extensions;

namespace DoorDashIntegration.Domain.Model.WebhookModel
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0017:Simplify object initialization",
        Justification = "Disabled for readability")]
    public partial class WebhookEvent
    {
        protected override WebhookEventState BuildState()
        {
            var state = new WebhookEventState(Id)
            {
                EntityId = Id,
                WebhookEventId = Id,
                EventCategory = EventCategory.GetDescription(),
                Delivery = Delivery,
                EventData = EventData,
                Created = Created,
                LastModified = LastModified
            };

            return state;
        }

        protected override void OnLoadState(WebhookEventState state)
        {
            Id = state.WebhookEventId;
            EventCategory = state.EventCategory.GetValueFromDescription<EventCategory>();
            Delivery = state.Delivery;
            EventData = state.EventData;
            Created = state.Created;
            LastModified = state.LastModified;
        }
    }
}
