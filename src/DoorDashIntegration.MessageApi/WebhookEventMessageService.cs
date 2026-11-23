using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Domain.Services;
using DoorDashIntegration.MessageApi.Helpers;
using DoorDashIntegration.Shared.DataResponseModel;

namespace DoorDashIntegration.MessageApi
{
    public class WebhookEventMessageService : IWebhookEventMessageService
    {
        private readonly ILogger<WebhookEventMessageService> _logger;
        private readonly IConfiguration _config;
        private readonly HttpClient _client;

        private const string MessageApiBaseError = "POST to Message API failed.";
        private const string MessageApiBaseSuccess = "POST to Message API succeeded.";

        public WebhookEventMessageService(IHttpClientFactory factory, ILogger<WebhookEventMessageService> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;

            var baseUrl = _config["MessageApiBaseUrl"];

            _client = factory.CreateClient("MessageApiClient");
            _client.BaseAddress = new Uri(baseUrl);
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<DataObjectResponse<WebhookEvent>> CreateMessageAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken)
        {
            var content = MessageHelper.CreateMessageContent(webhookEvent);
            var httpContent = new StringContent(
                content,
                Encoding.UTF8,
                "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, "api/v1/messages") { Content = httpContent };
            request.Headers.TryAddWithoutValidation("Ocp-Apim-Subscription-Key", _config["MessageApiSubscriptionKey"]);

#pragma warning disable CRR0029
            var response = await _client.SendAsync(request, cancellationToken);
#pragma warning restore CRR0029
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"{MessageApiBaseSuccess} EventCategory: {webhookEvent.EventCategory}, DeliveryId: {webhookEvent.Delivery?.DeliveryId}, DasherId: {webhookEvent.Delivery?.Dasher?.DasherId}, CreatedAt: {webhookEvent.Created}");
                return new DataObjectResponse<WebhookEvent>(DataLayerResultType.Created, webhookEvent);
            }

            var ex = MessageHelper.MapResponseToException(response);
            var result = new DataObjectResponse<WebhookEvent>(DataLayerResultType.Faulted, webhookEvent);
            result.SetError(new DataLayerError(ex.GetType().Name, $"{MessageApiBaseError} EventCategory: {webhookEvent.EventCategory}, DeliveryId: {webhookEvent.Delivery?.DeliveryId}, DasherId: {webhookEvent.Delivery?.Dasher?.DasherId}, CreatedAt: {webhookEvent.Created}. {ex.GetBaseException()}."));
            return result;
        }
    }
}
