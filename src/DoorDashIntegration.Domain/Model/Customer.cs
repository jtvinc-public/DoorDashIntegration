using DoorDashIntegration.Domain.Common;

namespace DoorDashIntegration.Domain.Model
{
    public class Customer
    {
        public StringValue? PhoneNumber { get; set; }
        public StringValue? FirstName { get; set; }
        public StringValue? LastName { get; set; }
        public StringValue? Email { get; set; }
    }
}
