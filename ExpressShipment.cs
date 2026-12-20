using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        // 3) Update All Shipment Types
        // Inherits from the abstract Shipment and implements EstimatedCost and
        // PrintShipment() using its own calculation and output.
        // Also implements ITrackable and IInsurable (8%).

        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, string city, string street, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, city, street)
        {
            ExtraFee = extraFee;
        }

        // 60 + 2 * 5 + 30 = 100
        public override decimal EstimatedCost => BaseCost + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

        // 8% of EstimatedCost
        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }
}