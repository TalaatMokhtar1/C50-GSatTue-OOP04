using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment08
{
    internal abstract class Shipment
    {
        private string trackingCode = "UNKNOWN";
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; private set; }

        public abstract decimal EstimatedCost { get; }

        protected Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, "Unknown", "Unknown", 1)
        {
        }

        protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street, buildingNumber);
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
            {
                Weight = newWeight + packingWeight;
            }
        }

        public abstract void PrintShipment();
    }
}
