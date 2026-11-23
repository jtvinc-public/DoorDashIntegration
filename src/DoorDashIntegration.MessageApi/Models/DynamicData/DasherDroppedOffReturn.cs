using System.Text.Json.Serialization;

namespace DoorDashIntegration.MessageApi.Models.DynamicData
{
    public class DasherDroppedOffReturn
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("orderNumber")]
        public string OrderNumber { get; set; }
    }
}
