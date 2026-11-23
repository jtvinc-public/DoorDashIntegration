using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Azure.Identity;
using DoorDashIntegration.Func.DependencyInjection;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

switch (string.Equals(builder.Configuration["ASPNETCORE_ENVIRONMENT"], "Local", StringComparison.OrdinalIgnoreCase))
{
    case false:
    {
        var vaultUri = builder.Configuration["AzureKeyVaultUri"];
        if (!string.IsNullOrEmpty(vaultUri))
        {
            builder.Configuration.AddAzureKeyVault(new Uri(vaultUri), new DefaultAzureCredential());
        }

        break;
    }
}

builder.Services.AddHttpClient();
builder.Services.InstallCommandHandlers();
builder.Services.AddDomainServices();
builder.Services.AddLogging();
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Build().Run();
