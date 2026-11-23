using DoorDashIntegration.Domain.Common;

namespace DoorDashIntegration.Domain.Model
{
    public class Vehicle
    {
        public StringValue? LicensePlateNumber { get; set; }
        public StringValue? Color { get; set; }
        public StringValue? Make { get; set; }
        public StringValue? Model { get; set; }
        public StringValue? Year { get; set; }
    }
}
