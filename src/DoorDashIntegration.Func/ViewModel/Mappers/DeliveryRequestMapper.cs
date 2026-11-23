using System;
using DoorDashIntegration.Domain.Common;
using DoorDashIntegration.Domain.Model;
using DoorDashIntegration.Domain.Model.WebhookModel;
using DoorDashIntegration.Func.ViewModel.Request;
using DoorDashIntegration.Shared.Extensions;

namespace DoorDashIntegration.Func.ViewModel.Mappers
{
    public static class DeliveryRequestMapper
    {
        public static Delivery ToDomain(this DeliveryRequest request)
        {
            return new Delivery
            {
                DeliveryId = ToStringValue(request.Id),
                DasherStatus = !string.IsNullOrEmpty(request.DasherStatus) ? request.DasherStatus.GetValueFromDescription<DasherStatus>() : DasherStatus.Unassigned,
                Status = !string.IsNullOrEmpty(request.Status) ? request.Status.GetValueFromDescription<DeliveryStatus>() : DeliveryStatus.Scheduled,
                QuotedDeliveryTime = !string.IsNullOrEmpty(request.QuotedDeliveryTime) ? DateTimeOffset.Parse(request.QuotedDeliveryTime) : null,
                Fee = Convert.ToDecimal(request.Fee),
                Rating = ToStringValue(request.Rating),
                PickupWindowStartTime = !string.IsNullOrEmpty(request.PickupWindowStartTime) ? DateTimeOffset.Parse(request.PickupWindowStartTime) : null,
                PickupWindowEndTime = !string.IsNullOrEmpty(request.PickupWindowEndTime) ? DateTimeOffset.Parse(request.PickupWindowEndTime) : null,
                DeliveryWindowStartTime = !string.IsNullOrEmpty(request.DeliveryWindowStartTime) ? DateTimeOffset.Parse(request.DeliveryWindowStartTime) : null,
                DeliveryWindowEndTime = !string.IsNullOrEmpty(request.DeliveryWindowEndTime) ? DateTimeOffset.Parse(request.DeliveryWindowEndTime) : null,
                ActualPickupTime = !string.IsNullOrEmpty(request.ActualPickupTime) ? DateTimeOffset.Parse(request.ActualPickupTime) : null,
                QuotedPickupTime = !string.IsNullOrEmpty(request.QuotedPickupTime) ? DateTimeOffset.Parse(request.QuotedPickupTime) : null,
                EstimatedPickupTime = !string.IsNullOrEmpty(request.EstimatedPickupTime) ? DateTimeOffset.Parse(request.EstimatedPickupTime) : null,
                EstimatedDeliveryTime = !string.IsNullOrEmpty(request.EstimatedDeliveryTime) ? DateTimeOffset.Parse(request.EstimatedDeliveryTime) : null,
                DropoffAddress = request.DropoffAddress?.ToDomain(),
                ExternalDeliveryId = ToStringValue(request.ExternalDeliveryId),
                ActualDeliveryTime = !string.IsNullOrEmpty(request.ActualDeliveryTime) ? DateTimeOffset.Parse(request.ActualDeliveryTime) : null,
                Tip = Convert.ToDecimal(request.Tip),
                SignatureRequired = Convert.ToBoolean(request.SignatureRequired),
                SignatureImageUrl = ToStringValue(request.SignatureImageUrl),
                DeliveryTrackingUrl = ToStringValue(request.DeliveryTrackingUrl),
                UpdatedAt = !string.IsNullOrEmpty(request.UpdatedAt) ? DateTimeOffset.Parse(request.UpdatedAt) : null,
                Currency = ToStringValue(request.Currency),
                DropoffInstructions = ToStringValue(request.DropoffInstructions),
                PickupAddress = request.PickupAddress?.ToDomain(),
                Dasher = request.Dasher?.ToDomain(),
                OrderValue = Convert.ToDecimal(request.OrderValue),
                PickupInstructions = ToStringValue(request.PickupInstructions),
                Customer = request.Customer?.ToDomain()
            };
        }

        public static DropoffAddress ToDomain(this DropoffAddressRequest request)
        {
            return new DropoffAddress
            {
                City = ToStringValue(request.City),
                State = ToStringValue(request.State),
                Street = ToStringValue(request.Street),
                Unit = ToStringValue(request.Unit),
                ZipCode = ToStringValue(request.ZipCode),
                DasherParkingDetails = ToStringValue(request.DasherParkingDetails)
            };
        }

        public static PickupAddress ToDomain(this PickupAddressRequest request)
        {
            return new PickupAddress
            {
                City = ToStringValue(request.City),
                State = ToStringValue(request.State),
                Street = ToStringValue(request.Street),
                Unit = ToStringValue(request.Unit),
                ZipCode = ToStringValue(request.ZipCode),
                DasherParkingDetails = ToStringValue(request.DasherParkingDetails)
            };
        }

        public static Dasher ToDomain(this DasherRequest request)
        {
            return new Dasher
            {
                DasherId = ToStringValue(request.Id),
                FirstName = ToStringValue(request.FirstName),
                LastName = ToStringValue(request.LastName),
                Location = request.Location?.ToDomain(),
                PhoneNumber = ToStringValue(request.PhoneNumber),
                ProfileImageUrl = ToStringValue(request.ProfileImageUrl),
                DasherPhoneNumberForCustomer = ToStringValue(request.DasherPhoneNumberForCustomer),
                Vehicle = request.Vehicle?.ToDomain()
            };
        }

        public static Location ToDomain(this LocationRequest request)
        {
            return new Location
            {
                Lat = ToStringValue(request.Lat),
                Lng = ToStringValue(request.Lng)
            };
        }

        public static Vehicle ToDomain(this VehicleRequest request)
        {
            return new Vehicle
            {
                Color = ToStringValue(request.Color),
                LicensePlateNumber = ToStringValue(request.LicensePlateNumber),
                Make = ToStringValue(request.Make),
                Model = ToStringValue(request.Model),
                Year = ToStringValue(request.Year)
            };
        }

        public static Customer ToDomain(this CustomerRequest request)
        {
            return new Customer
            {
                FirstName = ToStringValue(request.FirstName),
                LastName = ToStringValue(request.LastName),
                PhoneNumber = ToStringValue(request.PhoneNumber),
                Email = ToStringValue(request.Email)
            };
        }

        private static StringValue ToStringValue(string value)
        {
            return value == null ? null : new StringValue(value);
        }
    }
}
