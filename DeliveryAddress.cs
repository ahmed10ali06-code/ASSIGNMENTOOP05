using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENTOOP05;

internal class DeliveryAddress
{
    
    public int BuildingNumber { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public DeliveryAddress(string city1, string Street1, int BuildingNumber1)
    {

        City = city1;
        Street = Street1;
        BuildingNumber = BuildingNumber1;
    }
    //public DeliveryAddress(string city1, string Street1)
    //{
    //    City = city1;
    //    Street = Street1;
    //    BuildingNumber = 0;
    //}
    //public DeliveryAddress(string city1)
    //{
    //    City = city1;
    //    Street = "";
    //    BuildingNumber = 0;
    //}
    //public DeliveryAddress()
    //{
    //    City = " ";
    //    Street = " ";
    //    BuildingNumber = 0;
    //}

    public string GetFullAddress()
    {
        string fullAdress = BuildingNumber + " " + Street + " " + City;
        return fullAdress;
        //  return $"{BuildingNumber}  {Street} {City} ";
    }
    
}