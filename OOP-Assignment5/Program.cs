namespace OOP_Assignment5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle("Smart_delivery_management_System");
            Console.WriteLine();
            Shipment.GetTotalShipmentsCreated();
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Creating Shipments..");
            Console.WriteLine();

            DeliveryAddress addr1 = new DeliveryAddress("Cairo", "Tahrir St", 10);
            StandardShipment shipment1 = new StandardShipment("SH001", "Books", 3, 60, addr1);
            Console.WriteLine("Standard Shipment Created");

            DeliveryAddress addr2 = new DeliveryAddress("Cairo", "Nile St", 5);
            ExpressShipment shipment2 = new ExpressShipment("SH002", "Documents", 2, 55, addr2, 15);
            Console.WriteLine("Express Shipment Created");

            DeliveryAddress addr3 = new DeliveryAddress("Cairo", "corniche", 20);
            InternationalShipment shipment3 = new InternationalShipment("SH003", "Electronics", 8, 90, addr3, "italia", 40);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine();
            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Object cpying");
            Console.WriteLine();

            Shipment original = shipment1;
            Shipment assigned = original;
            Console.WriteLine("Original Shipment  : " + original.TrackingCode);
            Console.WriteLine("Assigned Shipment  : " + assigned.TrackingCode);
            Console.WriteLine();
            Console.WriteLine("Same Object : " + ReferenceEquals(original, assigned));
            Console.WriteLine();

            Console.WriteLine(new string('*', 42));
            Console.WriteLine("Shallow Copy");
            Console.WriteLine(new string('*', 42));
            Console.WriteLine();

            Shipment shallowCopy = shipment1.ShallowCopy();

            Console.WriteLine("Original Shipment Address : " + shipment1.Destination.City);
            Console.WriteLine("Copied Shipment Address   : " + shallowCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();

            shallowCopy.Destination.City = "Giza";

            Console.WriteLine("Original Shipment Address : " + shipment1.Destination.City);
            Console.WriteLine("Copied Shipment Address   : " + shallowCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Same DeliveryAddress Object : " + ReferenceEquals(shipment1.Destination, shallowCopy.Destination));
            Console.WriteLine();

            Console.WriteLine(new string('*', 42));
            Console.WriteLine("Deep Copy");
            Console.WriteLine(new string('*', 42));
            Console.WriteLine();

            Shipment deepCopy = shipment2.DeepCopy();

            Console.WriteLine("Original Shipment Address: " + shipment2.Destination.City);
            Console.WriteLine("Copied Shipment Address: " + deepCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();

            deepCopy.Destination.City = "Giza";

            Console.WriteLine("Original Shipment Address: " + shipment2.Destination.City);
            Console.WriteLine("Copied Shipment Address : " + deepCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Same DeliveryAddress Object : " + ReferenceEquals(shipment2.Destination, deepCopy.Destination));
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            shipment1.Status = ShipmentStatus.OutForDelivery;
            shipment2.Status = ShipmentStatus.Ready;
            shipment3.Status = ShipmentStatus.Delivered;

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2.GetSummary());
            Console.WriteLine(shipment3.GetSummary());
            Console.WriteLine();
            Console.WriteLine("SH001 Is Delivered: " + shipment1.IsDelivered());
            Console.WriteLine("SH003 Is Delivered: " + shipment3.IsDelivered());
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();

            shipment2.UpdateTrackingStatus(ShipmentStatus.OutForDelivery);
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();

            Console.WriteLine(new string('*', 42));
            Console.WriteLine("Delivery Center");
            Console.WriteLine(new string('*', 42));
            Console.WriteLine();
            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Partial method");
            Console.WriteLine();

            shipment2.UpdateTrackingStatus(ShipmentStatus.Delivered);
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Completed Assignmemt");
        }
    }
}
