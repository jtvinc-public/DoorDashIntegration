using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Func.ViewModel.Response;
using DoorDashIntegration.Shared.Extensions;

namespace DoorDashIntegration.Func.ViewModel.Mappers
{
    public static class WebhookEventResponseMapper
    {
        public static WebhookEventResponse ToResponse(this WebhookEvent webhookEvent)
        {
            return new WebhookEventResponse
            {
                WebhookEventId = webhookEvent.Id.Value,
                EventCategory = webhookEvent.EventCategory.GetDescription(),
                DeliveryId = webhookEvent.Delivery?.DeliveryId?.Value
            };
        }
    }
}
