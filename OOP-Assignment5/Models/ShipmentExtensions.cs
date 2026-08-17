using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment5
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shortType = shipment.ShipmentType.Replace(" Shipment", "");
            string statusText = GetStatusText(shipment.Status);
            return $"{shipment.TrackingCode} , {shortType} , {shipment.Weight} kg , {statusText}";
        }

        public static bool IsDelivered(this Shipment shipment){
            return shipment.Status == ShipmentStatus.Delivered;
        }

        private static string GetStatusText(ShipmentStatus status){
            switch (status)
            {
                case ShipmentStatus.Ready:
                    return "Ready";
                case ShipmentStatus.OutForDelivery:
                    return "In Transit";
                case ShipmentStatus.Delivered:
                    return "Delivered";
                default:
                    return "Unknown";
            }
        }
    }
}