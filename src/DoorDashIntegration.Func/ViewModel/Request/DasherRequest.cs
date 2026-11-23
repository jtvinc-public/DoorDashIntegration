using System.Text.Json.Serialization;

namespace DoorDashIntegration.Func.ViewModel.Request
{
    public class DasherRequest
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string LastName { get; set; }

        [JsonPropertyName("profile_image_url")]
        public string ProfileImageUrl { get; set; }

        [JsonPropertyName("dasher_phone_number_for_customer")]
        public string DasherPhoneNumberForCustomer { get; set; }

        [JsonPropertyName("vehicle")]
        public VehicleRequest Vehicle { get; set; }

        [JsonPropertyName("location")]
        public LocationRequest Location { get; set; }
    }
}
