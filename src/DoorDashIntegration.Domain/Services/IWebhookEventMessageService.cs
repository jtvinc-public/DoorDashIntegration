using System.Threading;
using System.Threading.Tasks;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Shared.DataResponseModel;

namespace DoorDashIntegration.Domain.Services
{
    public interface IWebhookEventMessageService
    {
        Task<DataObjectResponse<WebhookEvent>> CreateMessageAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken);

    }
}
