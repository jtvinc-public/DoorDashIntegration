
using Microsoft.Extensions.DependencyInjection;
using DoorDashIntegration.Domain.Services;
using DoorDashIntegration.MessageApi;

namespace DoorDashIntegration.Func.DependencyInjection
{
    public static class DomainServicesInstaller
    { 
        public static void AddDomainServices(this IServiceCollection services)
        {
            services.AddScoped<IWebhookEventMessageService, WebhookEventMessageService>();
        }
    }
}
