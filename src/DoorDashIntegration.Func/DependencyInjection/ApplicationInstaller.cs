using DoorDashIntegration.Application.Common;
using DoorDashIntegration.Application.ManageWebhookEvents.Commands;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Shared.ApplicationResponseModel;
using Microsoft.Extensions.DependencyInjection;

namespace DoorDashIntegration.Func.DependencyInjection
{
public static class ApplicationInstaller
{
    public static void InstallCommandHandlers(this IServiceCollection services)
    {
        services.AddTransient<ICommandHandler<WebhookEventCommand, ObjectResponse<WebhookEvent>>, WebhookEventCommandHandler>();
    }
}
}
