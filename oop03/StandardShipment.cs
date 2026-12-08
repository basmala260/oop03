using System;
using System.Collections.Generic;
using System.Text;

namespace oop3
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string? trackingCode, string? description,
     decimal weight, decimal deliveryFee, DeliveryAddress destination)
     :base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine(EstimatedCost);
        }
    }
}
