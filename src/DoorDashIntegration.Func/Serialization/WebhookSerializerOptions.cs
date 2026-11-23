using System.Text.Json;

namespace DoorDashIntegration.Func.Serialization
{
    public static class WebhookSerializerOptions
    {
        public static readonly JsonSerializerOptions Default = new JsonSerializerOptions
        {
            Converters = { new NumberToStringConverter() }
        };
    }
}
