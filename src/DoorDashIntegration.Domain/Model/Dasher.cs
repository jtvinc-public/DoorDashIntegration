using DoorDashIntegration.Domain.Common;

namespace DoorDashIntegration.Domain.Model
{
    public class Dasher
    {
        public StringValue? DasherId { get; set; }
        public StringValue? PhoneNumber { get; set; }
        public StringValue? FirstName { get; set; }
        public StringValue? LastName { get; set; }
        public StringValue? ProfileImageUrl { get; set; }
        public StringValue? DasherPhoneNumberForCustomer { get; set; }
        public Vehicle? Vehicle { get; set; }
        public Location? Location { get; set; }
    }
}
