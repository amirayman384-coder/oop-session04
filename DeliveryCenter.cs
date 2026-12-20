using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04
{
    internal class DeliveryCenter
    {
        // 7) Update DeliveryCenter
        // Reuse the existing DeliveryCenter. Add: void PrintTrackingStatuses()
        // It loops through all shipments and prints their tracking status
        // using the ITrackable interface.

        private readonly List<Shipment> _shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));
            _shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            foreach (Shipment s in _shipments)
            {
                s.PrintShipment();   // polymorphism through the abstract class
                Console.WriteLine();
                Console.WriteLine("------------------------------------------");
            }
        }

        // NEW
        public void PrintTrackingStatuses()
        {
            foreach (Shipment s in _shipments)
            {
                ITrackable trackable = (ITrackable)s;   // every shipment is ITrackable
                Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }
}
