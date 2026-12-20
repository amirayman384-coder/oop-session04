using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04
{
    internal abstract class Shipment
    {
        // 1) Convert Shipment into an Abstract Class
        //    (TrackingCode, Description, Weight, DeliveryFee, Destination
        //     with all validation rules kept)
        // 2) Create Abstract Members
        //    Abstract Property : decimal EstimatedCost  -> each type calculates its own
        //    Abstract Method   : void PrintShipment()   -> each type prints its own info

        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get => _destination;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Destination cannot be null.");
                _destination = value;
            }
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, string city, string street)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street);
        }

        // Shared part of the cost: delivery fee + weight * 5
        protected decimal BaseCost => DeliveryFee + Weight * 5;

        // Abstract members
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();
    }
}