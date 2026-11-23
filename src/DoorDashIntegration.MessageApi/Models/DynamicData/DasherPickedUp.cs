using System.Text.Json.Serialization;

namespace DoorDashIntegration.MessageApi.Models.DynamicData
{
    public class DasherPickedUp
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
    }
}
