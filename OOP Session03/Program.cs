/*
 Q1:Overloading: Same method name with different parameters
Overriding: A child class changes the method of the parent class

b :
Static Binding: The method is selected at compile time
Dynamic Binding: The method is selected at runtime

Q2:
a:It prevents other classes from inheriting from it
b:A sealed class cannot be inherited, while a sealed method cannot be overridden again
c:No, because it prevents further overriding in child classes
=======================================================================
*/


using System;

struct DeliveryAddress
{
    public string City;
    public string Street;
}

class Shipment
{
    public string TrackingCode;
    public string Description;
    public decimal Weight;
    public decimal DeliveryFee;
    public DeliveryAddress Destination;

    public Shipment(string code, string desc, decimal weight, decimal fee)
    {
        TrackingCode = code;
        Description = desc;
        Weight = weight;
        DeliveryFee = fee;
    }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }

    public void UpdateWeight(decimal weight)
    {
        Weight = weight;
    }

    public void UpdateWeight(decimal weight, decimal packing)
    {
        Weight = weight + packing;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
    }
}

class StandardShipment : Shipment
{
    public StandardShipment(string code, string desc, decimal weight, decimal fee)
        : base(code, desc, weight, fee)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nStandard Shipment");
        base.PrintShipment();
    }
}

class ExpressShipment : Shipment
{
    public decimal ExtraFee;

    public ExpressShipment(string code, string desc, decimal weight,
        decimal fee, decimal extra)
        : base(code, desc, weight, fee)
    {
        ExtraFee = extra;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + ExtraFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nExpress Shipment");
        base.PrintShipment();
        Console.WriteLine("Extra Fee: " + ExtraFee);
    }
}

class InternationalShipment : Shipment
{
    public string Country;
    public decimal CustomsFee;

    public InternationalShipment(string code, string desc,
        decimal weight, decimal fee, string country, decimal customs)
        : base(code, desc, weight, fee)
    {
        Country = country;
        CustomsFee = customs;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + CustomsFee; }
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("Customs Report");
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nInternational Shipment");
        base.PrintShipment();
        Console.WriteLine("Country: " + Country);
        Console.WriteLine("Customs Fee: " + CustomsFee);
    }
}

sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string code, string desc,
        decimal weight, decimal fee)
        : base(code, desc, weight, fee)
    {
    }
}

class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string code, string desc,
        decimal weight, decimal fee, string country, decimal customs)
        : base(code, desc, weight, fee, country, customs)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("Priority Customs Report");
    }
}

class Driver
{
    public int DriverId;
    public string FullName;
    public string PhoneNumber;
}

class DeliveryCenter
{
    public Driver Driver;

    Shipment[] shipments = new Shipment[20];
    int count = 0;

    public void AddShipment(Shipment s)
    {
        shipments[count] = s;
        count++;
    }

    public Shipment this[int index]
    {
        get { return shipments[index]; }
    }

    public Shipment this[string code]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == code)
                    return shipments[i];
            }

            return null;
        }
    }

    public void RemoveShipment(string code)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == code)
            {
                for (int j = i; j < count - 1; j++)
                    shipments[j] = shipments[j + 1];

                count--;
                break;
            }
        }
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("Delivery Center");
        Console.WriteLine("Driver: " + Driver.FullName);

        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();
        }
    }
}

static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment s)
    {
        s.PrintShipment();
    }
}

class Program
{
    static void Main()
    {
        Driver d = new Driver();
        d.DriverId = 1;
        d.FullName = "Ahmed Mohamed";
        d.PhoneNumber = "01000000000";

        DeliveryCenter center = new DeliveryCenter();
        center.Driver = d;

        StandardShipment s1 =
            new StandardShipment("SH001", "Laptop", 3, 80);

        ExpressShipment s2 =
            new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30);

        InternationalShipment s3 =
            new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100);

        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        center.PrintAllShipments();

        Console.WriteLine("\nUsing DeliveryHelper");

        DeliveryHelper.PrintShipmentDetails(s1);
        DeliveryHelper.PrintShipmentDetails(s2);
        DeliveryHelper.PrintShipmentDetails(s3);

        Console.WriteLine("\nUpdating Weight");

        Console.WriteLine("Original Weight: " + s1.Weight);

        s1.UpdateWeight(5);
        Console.WriteLine("Updated Weight: " + s1.Weight);

        s1.UpdateWeight(5, 0.5m);
        Console.WriteLine("Weight After Packing: " + s1.Weight);

        Shipment[] list = { s1, s2, s3 };

        Console.WriteLine("\nPrinting Shipment Array");

        for (int i = 0; i < list.Length; i++)
        {
            list[i].PrintShipment();
        }
    }
}
