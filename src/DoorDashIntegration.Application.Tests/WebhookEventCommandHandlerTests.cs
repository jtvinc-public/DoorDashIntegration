using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using DoorDashIntegration.Application.ManageWebhookEvents.Commands;
using DoorDashIntegration.Domain.Model;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Domain.Services;
using DoorDashIntegration.Shared.ApplicationResponseModel;
using DoorDashIntegration.Shared.DataResponseModel;
using Xunit;

namespace DoorDashIntegration.Application.Tests
{
    public class WebhookEventCommandHandlerTests
    {
        private readonly CancellationToken _cancellationToken;
        private readonly ServiceProvider _services;
        private readonly Mock<IWebhookEventMessageService> _webhookEventMessageService;

        public WebhookEventCommandHandlerTests()
        {
            var services = new ServiceCollection();

            _webhookEventMessageService = new Mock<IWebhookEventMessageService>();
            _cancellationToken = CancellationToken.None;

            services.AddScoped(s => _webhookEventMessageService.Object);
            services.AddTransient<WebhookEventCommandHandler>();

            _services = services.BuildServiceProvider();
        }

        [Fact]
        public async Task WebhookEventCommand_CanHandle_ValidCommandParameters()
        {
            var handler = _services.GetRequiredService<WebhookEventCommandHandler>();
            var request = new WebhookEventCommand("dasher_dropped_off", new Delivery(), null, DateTimeOffset.UtcNow.ToString());
            var callback = WebhookEvent.Create(EventCategory.DasherDroppedOff, new Delivery(),  null!, DateTimeOffset.UtcNow);

            var response = new DataObjectResponse<WebhookEvent>(DataLayerResultType.Created, callback);
            _webhookEventMessageService.Setup(s => s.CreateMessageAsync(callback, _cancellationToken))
                .Returns(Task.FromResult(response));

            Assert.IsType<ObjectResponse<WebhookEvent>>(await handler.HandleAsync(request, _cancellationToken));
            Assert.Null(response.Error);
            Assert.True(response.ResultType == DataLayerResultType.Created);
            Assert.NotNull(response.Result.Id);
        }

        [Theory]
        [InlineData(null)]
        public async Task Create_NullDelivery_Returns_Error(Delivery delivery)
        {
            var handler = _services.GetRequiredService<WebhookEventCommandHandler>();
            var request = new WebhookEventCommand("dasher_dropped_off", delivery, null, DateTimeOffset.UtcNow.ToString());
            var response = await handler.HandleAsync(request, _cancellationToken);

            Assert.NotNull(response.Error);
        }
    }
}
