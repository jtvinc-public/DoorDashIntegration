using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.Text.Json;
using DoorDashIntegration.Domain.Model;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.MessageApi.Models;
using DoorDashIntegration.Shared.DataResponseModel;
using Xunit;

namespace DoorDashIntegration.MessageApi.Tests
{
    public class WebhookEventMessageServiceTests
    {
        private readonly CancellationToken _cancellationToken;
        private readonly ServiceProvider _services;
        private readonly Mock<IHttpClientFactory> _httpClientFactory;
        private readonly Mock<IConfiguration> _config;

        public WebhookEventMessageServiceTests()
        {
            var services = new ServiceCollection();

            _httpClientFactory = new Mock<IHttpClientFactory>();
            _config = new Mock<IConfiguration>();
            var logger = new Mock<ILogger<WebhookEventMessageService>>();

            services.AddSingleton(s => _httpClientFactory.Object);
            services.AddSingleton(s => _config.Object);
            services.AddTransient(s => logger.Object);
            services.AddScoped<WebhookEventMessageService>();

            _cancellationToken = CancellationToken.None;

            _services = services.BuildServiceProvider();
        }

        [Fact]
        public async Task Service_Will_Return_Success_For_SuccessfulMessageSent()
        {
            _config.SetupGet(s => s["MessageApiBaseUrl"]).Returns("https://yourapi");
            _config.SetupGet(s => s["MessageApiSubscriptionKey"]).Returns("123abc");

            var callback = WebhookEvent.Create(EventCategory.DasherDroppedOff,
                new Delivery()
                {
                    Customer = new Customer { Email = "jtvdev1@gmail.com", FirstName = "FirtName", LastName = "LastName", PhoneNumber = "6026384090" }, 
                    Dasher = new Dasher{ DasherId = "12345", Location = new Location(), Vehicle = new Vehicle()}, 
                    DasherStatus = DasherStatus.DroppedOff,
                    Status = DeliveryStatus.Delivered,
                    DropoffAddress = new DropoffAddress(), 
                    PickupAddress = new PickupAddress()
                }, null!, DateTimeOffset.UtcNow);

            var clientHandlerMock = new Mock<DelegatingHandler>();
            clientHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK))
                .Verifiable();
            clientHandlerMock.As<IDisposable>().Setup(s => s.Dispose());

            var httpClient = new HttpClient(clientHandlerMock.Object);
            _httpClientFactory.Setup(s => s.CreateClient(It.IsAny<string>())).Returns(httpClient);

            var service = _services.GetRequiredService<WebhookEventMessageService>();

            var response = await service.CreateMessageAsync(callback, _cancellationToken);

            Assert.IsType<DataObjectResponse<WebhookEvent>>(response);
            Assert.True(response.Result.EventCategory == EventCategory.DasherDroppedOff);
            Assert.True(response.Result.Delivery.Customer.Email.Equals("jtvdev1@gmail.com"));
            Assert.Null(response.Error);
            Assert.True(response.ResultType == DataLayerResultType.Created);
            Assert.NotNull(response.Result.Id);
        }

        [Fact]
        public async Task Service_Will_Return_Failure_ForBadRequest()
        {
            _config.SetupGet(s => s["MessageApiBaseUrl"]).Returns("https://yourapi");
            _config.SetupGet(s => s["MessageApiSubscriptionKey"]).Returns("123abc");

            var callback = WebhookEvent.Create(EventCategory.DasherDroppedOff,
                new Delivery()
                {
                    Customer = new Customer { Email = "jtvdev1@gmail.com", FirstName = "FirtName", LastName = "LastName", PhoneNumber = "6026384090" },
                    Dasher = new Dasher { DasherId = "12345", Location = new Location(), Vehicle = new Vehicle() },
                    DasherStatus = DasherStatus.DroppedOff,
                    Status = DeliveryStatus.Delivered,
                    DropoffAddress = new DropoffAddress(),
                    PickupAddress = new PickupAddress()
                }, null, DateTimeOffset.UtcNow);

            var content = System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new MessageErrorResponse() {Key = "error", Message = "Mock Error"}));
            var message = new HttpResponseMessage(HttpStatusCode.BadRequest) {Content = new ByteArrayContent(content)};

            var clientHandlerMock = new Mock<DelegatingHandler>();
            clientHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(message)
                .Verifiable();
            clientHandlerMock.As<IDisposable>().Setup(s => s.Dispose());

            var httpClient = new HttpClient(clientHandlerMock.Object);
            _httpClientFactory.Setup(s => s.CreateClient(It.IsAny<string>())).Returns(httpClient);

            var service = _services.GetRequiredService<WebhookEventMessageService>();

            var response = await service.CreateMessageAsync(callback, _cancellationToken);

            Assert.IsType<DataObjectResponse<WebhookEvent>>(response);
            Assert.True(response.Result.EventCategory == EventCategory.DasherDroppedOff);
            Assert.True(response.Result.Delivery.Customer.Email.Equals("jtvdev1@gmail.com"));
            Assert.NotNull(response.Error);
            Assert.True(response.ResultType == DataLayerResultType.Faulted);
            Assert.NotNull(response.Result.Id);
        }
    }
}
