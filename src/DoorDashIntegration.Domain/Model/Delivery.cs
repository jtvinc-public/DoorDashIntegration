using System;
using DoorDashIntegration.Domain.Common;
using DoorDashIntegration.Domain.Model.WebhookModel;

namespace DoorDashIntegration.Domain.Model
{
    public class Delivery
    {
        public StringValue? DeliveryId { get; set; }
        public DeliveryStatus Status { get; set; }
        public DasherStatus DasherStatus { get; set; }
        public DateTimeOffset? QuotedDeliveryTime { get; set; }
        public decimal Fee { get; set; }
        public StringValue? Rating { get; set; }
        public DateTimeOffset? PickupWindowStartTime { get; set; }
        public DateTimeOffset? PickupWindowEndTime { get; set; }
        public DateTimeOffset? DeliveryWindowStartTime { get; set; }
        public DateTimeOffset? DeliveryWindowEndTime { get; set; }
        public DateTimeOffset? ActualPickupTime { get; set; }
        public DateTimeOffset? QuotedPickupTime { get; set; }
        public DateTimeOffset? EstimatedPickupTime { get; set; }
        public DateTimeOffset? EstimatedDeliveryTime { get; set; }
        public DropoffAddress? DropoffAddress { get; set; }
        public StringValue? ExternalDeliveryId { get; set; }
        public DateTimeOffset? ActualDeliveryTime { get; set; }
        public decimal Tip { get; set; }
        public bool SignatureRequired { get; set; }
        public StringValue? SignatureImageUrl { get; set; }
        public StringValue? DeliveryTrackingUrl { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public StringValue? Currency { get; set; }
        public StringValue? DropoffInstructions { get; set; }
        public PickupAddress? PickupAddress { get; set; }
        public Dasher? Dasher { get; set; }
        public decimal OrderValue { get; set; }
        public StringValue? PickupInstructions { get; set; }
        public Customer? Customer { get; set; }
    }
}
