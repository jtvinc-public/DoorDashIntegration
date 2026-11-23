using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DoorDashIntegration.Application.Common;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Domain.Services;
using DoorDashIntegration.Shared;
using DoorDashIntegration.Shared.ApplicationResponseModel;
using DoorDashIntegration.Shared.DataResponseModel;
using DoorDashIntegration.Shared.Extensions;

namespace DoorDashIntegration.Application.ManageWebhookEvents.Commands
{
    public class WebhookEventCommandHandler(IWebhookEventMessageService webhookEventService)
        : ICommandHandler<WebhookEventCommand, ObjectResponse<WebhookEvent>>
    {
        public async Task<ObjectResponse<WebhookEvent>> HandleAsync(WebhookEventCommand request, CancellationToken cancellationToken)
        {
            var inputResponse = ValidateInput(request);
            if (inputResponse != null)
                return inputResponse;

            ObjectResponse<WebhookEvent> result;

            // Return without error for event categories we aren't interested in.
            var category = !string.IsNullOrEmpty(request.EventCategory)
                ? request.EventCategory.GetValueFromDescription<EventCategory>()
                : EventCategory.DeliveryCreated;

            if (category != EventCategory.DasherPickedUp
                && category != EventCategory.DasherDroppedOffReturn
                && category != EventCategory.DasherDroppedOff)
            {
                return new ObjectResponse<WebhookEvent>(WebhookEvent.Create(WebhookEventId.NewId()));
            }

            var dataResponse = await webhookEventService.CreateMessageAsync(WebhookEvent.Create(
                category, 
                request.Delivery,
                request.EventData, 
                DateTimeOffset.Parse(request.CreatedAt)),
                cancellationToken);

            if (dataResponse.ResultType == DataLayerResultType.Faulted)
            {
                var error = new ApplicationError(
                    FailureCategory.ServerError,
                    dataResponse.Error.Type,
                    dataResponse.Error.Message,
                    dataResponse.Error.Exception);

                result = new ObjectResponse<WebhookEvent>(error);
            }
            else
            {
                result = new ObjectResponse<WebhookEvent>(
                    dataResponse.Result,
                    SuccessStatusMapping[dataResponse.ResultType]);
            }

            return result;
        }

        private static IDictionary<DataLayerResultType, ApplicationResult> SuccessStatusMapping
            => new Dictionary<DataLayerResultType, ApplicationResult>
            {
                [DataLayerResultType.Created] = ApplicationResult.Ok
            };

        private ObjectResponse<WebhookEvent> ValidateInput(WebhookEventCommand request)
        {
            try
            {
                Ensure.IsNotNull(request.EventCategory, nameof(request.EventCategory));
                Ensure.IsNotNull(request.Delivery, nameof(request.Delivery));
            }
            catch (ArgumentException ex)
            {
                var error = new ApplicationError(
                    FailureCategory.ClientInputError,
                    ex.GetType().ToString(),
                    ex.GetBaseException().Message,
                    ex);

                return new ObjectResponse<WebhookEvent>(error);
            }

            return null;
        }
    }
}
