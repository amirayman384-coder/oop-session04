using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        // 3) Update All Shipment Types
        // Inherits from the abstract Shipment and implements EstimatedCost and
        // PrintShipment() using its own calculation and output.
        // Also implements ITrackable and IInsurable (5%).

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, string city, string street)
            : base(trackingCode, description, weight, deliveryFee, city, street) { }

        // 80 + 3 * 5 = 95
        public override decimal EstimatedCost => BaseCost;

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

        // 5% of EstimatedCost
        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }
}