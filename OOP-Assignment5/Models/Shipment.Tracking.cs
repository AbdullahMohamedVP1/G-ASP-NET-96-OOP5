using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment5
{
    public abstract partial class Shipment{
        public void UpdateTrackingStatus(ShipmentStatus newStatus){
            Status = newStatus;
            OnTrackingStatusChanged(GetStatusDisplayName(newStatus));
        }
        partial void OnTrackingStatusChanged(string newStatus){
            Console.WriteLine("Tracking status changed to: " + newStatus);
        }
        private string GetStatusDisplayName(ShipmentStatus status)
        {
            if (status == ShipmentStatus.Ready)
                return "Ready";
            if (status == ShipmentStatus.OutForDelivery)
                return "Out For Delivery";
            if (status == ShipmentStatus.Delivered)
                return "Delivered";

            return status.ToString();
        }
    }
}