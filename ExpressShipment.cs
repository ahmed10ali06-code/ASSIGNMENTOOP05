using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENTOOP05
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal delivaryfee, DeliveryAddress destination, decimal extraFee) :
            base(trackingCode, description, weight, delivaryfee, destination)
        {
            ExtraFee = extraFee;
        }
        public override decimal EstimatedCost => base.EstimatedCost + extraFee;

    }
}
