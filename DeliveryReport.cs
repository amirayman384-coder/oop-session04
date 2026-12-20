using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04
{
    internal static class DeliveryReport
    {
        // 6) Create DeliveryReport
        //   PrintShipment(ITrackable shipment)  -> prints the tracking status of any shipment
        //   PrintInsurance(IInsurable shipment) -> prints the insurance cost of any shipment

        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment switch
            {
                StandardShipment => "Standard Shipment",
                ExpressShipment => "Express Shipment",
                InternationalShipment => "International Shipment",
                _ => shipment.GetType().Name
            };

            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }
}