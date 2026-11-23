using DoorDashIntegration.Domain.Common;

namespace DoorDashIntegration.Domain.Model
{
    public class DropoffAddress
    {
        public StringValue? City { get; set; }
        public StringValue? State { get; set; }
        public StringValue? Street { get; set; }
        public StringValue? Unit { get; set; }
        public StringValue? ZipCode { get; set; }
        public StringValue? DasherParkingDetails { get; set; }
    }
}
