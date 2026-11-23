using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Nodes;
using DoorDashIntegration.Application.Common;
using DoorDashIntegration.Application.ManageWebhookEvents.Commands;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Func.Serialization;
using DoorDashIntegration.Func.ViewModel.Mappers;
using DoorDashIntegration.Func.ViewModel.Request;
using DoorDashIntegration.Func.ViewModel.Response;
using DoorDashIntegration.Shared.ApplicationResponseModel;

namespace DoorDashIntegration.Func
{
    [ExcludeFromCodeCoverage]
    public class DoorDashCallback(
        ILogger<DoorDashCallback> logger,
        ICommandHandler<WebhookEventCommand, ObjectResponse<WebhookEvent>> webhookEventHandler)
        : BaseCallback(logger)
    {
        private readonly CancellationToken _cancellationToken = CancellationToken.None;

        [Function("DoorDashCallback")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "POST", Route = "doordash/callback")] HttpRequest request)
        {
            try
            {
                var requestBody = await new StreamReader(request.Body).ReadToEndAsync(_cancellationToken).ConfigureAwait(false);
                logger.LogInformation($"Door Dash callback registered. Payload: {RemovePii(requestBody)}");
                var payload = JsonSerializer.Deserialize<WebhookEventRequest>(requestBody, WebhookSerializerOptions.Default);

                var webhookEventCommand = new WebhookEventCommand(payload?.EventCategory,
                    payload?.Delivery?.ToDomain(), payload?.EventData, payload?.CreatedAt);

                var result = await webhookEventHandler.HandleAsync(webhookEventCommand, _cancellationToken).ConfigureAwait(false);

                return ConstructResponse<WebhookEvent, WebhookEventResponse>(result, WebhookEventResponseMapper.ToResponse);
            }
            catch (Exception ex)
            {
                return MapUnhandledException(ex);
            }
        }

        private IActionResult MapUnhandledException(Exception ex)
        {
            var error = new ApplicationError(
                FailureCategory.ServerError,
                ex.GetType().ToString(),
                ex.GetBaseException().Message,
                ex);

            return new OkObjectResult(ConstructError(error));
        }

        private static string RemovePii(string payload)
        {
            var root = JsonNode.Parse(payload)?.AsObject();

            if (root != null)
            {
                foreach (var property in root.ToList())
                {
                    if (!property.Key.Contains("delivery") || property.Value is not JsonObject delivery)
                    {
                        continue;
                    }

                    var customerProperty = delivery.FirstOrDefault(p => p.Key.Contains("customer"));
                    if (customerProperty.Key != null)
                    {
                        delivery.Remove(customerProperty.Key);
                    }

                    delivery.Add("customer", "PII - Removed For Logging");
                    break;
                }

                return root.ToJsonString();
            }

            return payload;
        }
    }
}
