#region Q1
//question 1
//a) method overloading is when we have multiple methods with the same name in the same class
//but different parameters (count, type, or order) and it happens at compile time.
//method overriding is when a child class rewrites a virtual or abstract method from the parent class
//with the exact same name and parameters using override keyword, and it happens at runtime.

//b) static binding (early binding) is decided by the compiler before the program runs based on the
//reference type like in overloading and method hiding.
//dynamic binding (late binding) is decided at runtime by the CLR based on the actual object type
//in memory like in virtual and override methods.
#endregion

#region Q2
//question 2
//a) sealed on a class prevents any other class from inheriting from it, it stops the inheritance chain completely.

//b) sealed class stops inheritance for the whole class so nobody can derive from it.
//sealed method allows the class to be inherited normally, but stops further overriding for that specific method down the chain.

//c) no, a sealed method cannot be overridden because the sealed keyword locks it at that level and if a child class
//tries to override it, it will give a compile time error (CS0239). (it can still be hidden using new keyword though).
#endregion

using System;

#region Del_adress
public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    private int _buildingNumber;
    public int BuildingNumber
    {
        get
        {
            return _buildingNumber;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("building number cant be negative !!");
                _buildingNumber = 0;
            }
            else
            {
                _buildingNumber = value;
            }
        }
    }

    public DeliveryAddress(string City, string Street, int BuildingNumber)
    {
        this.City = City;
        this.Street = Street;
        this._buildingNumber = 0;
        this.BuildingNumber = BuildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{City} , {Street} , {BuildingNumber}";
    }
}
#endregion

#region Driver
public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
#endregion

#region shipment
public class Shipment
{
    private string _TrackingCode;
    private string _Description;
    private decimal _weight;
    private decimal _DeliveryFee;
    private DeliveryAddress _Destination;

    public string TrackingCode
    {
        get
        {
            return _TrackingCode;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid TrackingCode.");
            }
            else
            {
                _TrackingCode = value;
            }
        }
    }

    public string Description
    {
        get
        {
            return _Description;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid Description.");
            }
            else
            {
                _Description = value;
            }
        }
    }

    public decimal Weight
    {
        get
        {
            return _weight;
        }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid Weight.");
            }
            else
            {
                _weight = value;
            }
        }
    }

    public decimal DeliveryFee
    {
        get
        {
            return _DeliveryFee;
        }
        private set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid DeliveryFee.");
            }
            else
            {
                _DeliveryFee = value;
            }
        }
    }

    public DeliveryAddress Destination
    {
        get
        {
            return _Destination;
        }
        set
        {
            _Destination = value;
        }
    }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public Shipment()
    {
    }

    public Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    // Method Overloading 1
    public void UpdateWeight(decimal newWeight)
    {
        Weight = newWeight;
    }

    // Method Overloading 2
    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        Weight = newWeight + extraPackingWeight;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}
#endregion

#region StandardShipment
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        base.PrintShipment();
        Console.WriteLine();
    }
}
#endregion

#region ExpressShipment
public class ExpressShipment : Shipment
{
    private decimal _ExtraFee;
    public decimal ExtraFee
    {
        get
        {
            return _ExtraFee;
        }
        set
        {
            if (value >= 0)
            {
                _ExtraFee = value;
            }
            else
            {
                Console.WriteLine("invalid extrafee");
            }
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + _ExtraFee; }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        base.PrintShipment();
        Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        Console.WriteLine();
    }
}
#endregion

#region InternationalShipment
public class InternationalShipment : Shipment
{
    private string _DestinationCountry;
    private decimal _CustomsFee;

    public string DestinationCountry
    {
        get
        {
            return _DestinationCountry;
        }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _DestinationCountry = value;
            }
            else
            {
                Console.WriteLine("invalid value");
            }
        }
    }

    public decimal CustomsFee
    {
        get
        {
            return _CustomsFee;
        }
        set
        {
            if (value >= 0)
            {
                _CustomsFee = value;
            }
            else
            {
                Console.WriteLine("invalid customs fee");
            }
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + _CustomsFee; }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        base.PrintShipment();
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        Console.WriteLine();
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Customs Report generated for {TrackingCode} to {DestinationCountry}");
    }
}
#endregion

#region PriorityInternationalShipment
public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine($"Priority Customs Report generated for {TrackingCode} to {DestinationCountry}");
    }
}

// if we try to inherit from PriorityInternationalShipment and override GenerateCustomsReport:
// public class TestPriority : PriorityInternationalShipment
// {
//     public override void GenerateCustomsReport() { } // Error CS0239: cannot override because it is sealed
// }
#endregion

#region CompletedShipment
public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}

// if we try to inherit from CompletedShipment:
// public class SubCompleted : CompletedShipment { } // Error CS0509: cannot derive from sealed type 'CompletedShipment'
#endregion

#region DeliveryCenter
public class DeliveryCenter
{
    public string CenterName { get; set; }
    public Driver Driver { get; set; }
    private Shipment[] _shipments = new Shipment[20];

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= _shipments.Length)
            {
                return null;
            }
            return _shipments[index];
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
            {
                _shipments[index] = value;
            }
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return null;
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                {
                    return _shipments[i];
                }
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
        {
            return false;
        }

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < 20; i++)
        {
            if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine($"Delivery Center: {CenterName}");
        if (Driver != null)
        {
            Console.WriteLine($"Driver: {Driver.FullName}");
        }
        Console.WriteLine();

        for (int i = 0; i < 20; i++)
        {
            if (_shipments[i] != null)
            {
                _shipments[i].PrintShipment();
            }
        }
    }
}
#endregion

#region DeliveryHelper
public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}
#endregion

#region Program
class Program
{
    static void Main()
    {
        // a. Create a Driver
        Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

        // b. Create a DeliveryCenter
        DeliveryCenter D = new DeliveryCenter();
        D.CenterName = "Cairo Main Center";

        // c. Assign the Driver to the DeliveryCenter
        D.Driver = driver;

        // d, e, f. Create one Standard, Express, International Shipment
        StandardShipment S = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Nasr City", 15));
        ExpressShipment E = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Alexandria", "Smouha", 10), 30);
        InternationalShipment I = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Giza", "Dokki", 5), "Germany", 100);

        // g. Add all shipments to the DeliveryCenter
        D.AddShipment(S);
        D.AddShipment(E);
        D.AddShipment(I);

        // h. Print all shipments using PrintAllShipments()
        D.PrintAllShipments();

        // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment
        Console.WriteLine("Printing Using DeliveryHelper...");
        DeliveryHelper.PrintShipmentDetails(S);
        Console.WriteLine("Standard Shipment Printed Successfully.\n");

        DeliveryHelper.PrintShipmentDetails(E);
        Console.WriteLine("Express Shipment Printed Successfully.\n");

        DeliveryHelper.PrintShipmentDetails(I);
        Console.WriteLine("International Shipment Printed Successfully.\n");

        // j. Demonstrate both versions of UpdateWeight()
        Console.WriteLine("Updating Weight.");
        Console.WriteLine($"Original Weight: {S.Weight} KG");

        S.UpdateWeight(5);
        Console.WriteLine($"Updated Weight: {S.Weight} KG");

        S.UpdateWeight(5, 0.5m);
        Console.WriteLine($"Updated Weight After Packing: {S.Weight} KG\n");

        // k. Build a Shipment[] holding mixed types and print all of them in a loop
        Console.WriteLine("Printing Using Shipment []");
        Shipment[] arr = new Shipment[] { S, E, I };
        foreach (Shipment item in arr)
        {
            item.PrintShipment();
        }

        // l. Demonstrate the sealed class and sealed method
        CompletedShipment comp = new CompletedShipment("SH004", "Books", 2, 40, new DeliveryAddress("Cairo", "Maadi", 22));
        PriorityInternationalShipment prio = new PriorityInternationalShipment("SH005", "Server", 10, 200, new DeliveryAddress("Alexandria", "Gleem", 8), "UK", 150);
        prio.GenerateCustomsReport();
    }
}
#endregion