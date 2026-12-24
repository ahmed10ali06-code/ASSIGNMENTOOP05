using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Security.Cryptography;
using System.Text;
using ASSIGNMENTOOP05.NewFolder;

namespace ASSIGNMENTOOP05;

internal partial class Shipment : ITrackable
{
    public static int Counter = 0;

    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;
    private DeliveryAddress destination;
    public DeliveryAddress Destination
    {
        get { return destination; }
        set { destination = value; }
    }

    public string TrackingCode
    {
        get
        {
            return trackingCode;
        }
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
        get
        {
            return description;
        }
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
        get
        {
            return weight;
        }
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
        get
        {
            return deliveryFee;
        }
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }


        }
    }

    public virtual decimal EstimatedCost=> DeliveryFee + (Weight * 5);

    static Shipment()
    {
        Counter = 0;
        Console.WriteLine("Shipment System Initialized");
    }
    public Shipment(string trackingCode)
    {
        Counter++;
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
    }
    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        Counter++;

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            deliveryFee = newFee;

        }


    }
    public virtual void PrintShipment()
    {
        Console.WriteLine($"TrackingCode: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"DeliveryFee: {DeliveryFee}");
        Console.WriteLine($"Destination: {Destination?.GetFullAddress()}");
        Console.WriteLine($"EstimatedCost: {EstimatedCost}");
    }

    public decimal updateWeight(decimal weightUpdate)
    {
        if (weightUpdate <= 0)
        {
            return weight;
        }
        else
        {
            weight = weightUpdate;
            return weight;
        }
    }
    public decimal updateWeight(decimal weightUpdate, decimal extraPackingWeight)
    {
        if (weightUpdate > 0 && extraPackingWeight > 0)
        {
            weight = weightUpdate + extraPackingWeight;
            return weight;
        }
        else return weight;
    }
    public Shipment CopyShipment()
    {
        Counter++;
        return new Shipment(TrackingCode, Description, Weight, DeliveryFee, Destination);
    }
    public Shipment ShallowCopy()
    {
        Counter++;
        return (Shipment)this.MemberwiseClone();
    }
    public Shipment DeepCopy()
    {
        Counter++;
        Shipment copy = (Shipment)this.MemberwiseClone();
        copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
        return copy;
    }
    public static int GetTotalShipmentsCreated()
    {
        return Counter;
    }
    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }
    public virtual decimal CalculateInsurance() => EstimatedCost * 0.05m;

    partial void GetName(string name)
    {
        Console.WriteLine($"My name is {name}");
    }

}
