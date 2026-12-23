using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENTOOP05
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
        public override decimal EstimatedCost => base.EstimatedCost;


    }
}
