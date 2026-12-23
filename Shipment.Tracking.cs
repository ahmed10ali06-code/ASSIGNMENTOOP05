using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENTOOP05
{
    internal partial class Shipment
    {
        public string TrackingStatus { get; set; }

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


    }
}
