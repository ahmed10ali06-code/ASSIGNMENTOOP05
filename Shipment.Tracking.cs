using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENTOOP05
{
    internal partial class Shipment
    {
        public string TrackingStatus { get; set; } = "In Transit";

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} status: {TrackingStatus}";
        }
        partial void OnTrackingStatusChanged(string newStatus);
        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus); 
        }
        //partial method with Implemention
        partial void GetName(string name);
        //partial method without Implemention
        partial void Ignor();

    }
}
