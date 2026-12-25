namespace GN50_C_OOP04;

// Assignment 04 - Smart Delivery Management System (abstraction, abstract classes, interfaces).
// Builds on Assignment 03: every member and validation rule from that project is kept.

#region Requirement 1
// 1 Convert Shipment into an Abstract Class. Change the Shipment class into an abstract class. It
// should still contain, with all validation rules kept: TrackingCode (string), Description
// (string), Weight (decimal), DeliveryFee (decimal), Destination (DeliveryAddress).
public class DeliveryAddress
{
    public DeliveryAddress(string city, string street, int number)
    {
        City = city;
        Street = street;
        Number = number;
    }

    public string City { get; set; }
    public string Street { get; set; }
    public int Number { get; set; }

    public override string ToString() => $"{Number} {Street}, {City}";
}

public abstract partial class Shipment
{
    protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode)) throw new ArgumentException("Tracking code cannot be empty.");
        if (weight <= 0) throw new ArgumentException("Weight must be greater than zero.");
        if (deliveryFee < 0) throw new ArgumentException("Delivery fee cannot be negative.");
        if (destination is null) throw new ArgumentNullException(nameof(destination));

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public string TrackingCode { get; }
    public string Description { get; }
    public decimal Weight { get; protected set; }
    public decimal DeliveryFee { get; }
    public DeliveryAddress Destination { get; set; }

    public void UpdateWeight(decimal weight)
    {
        if (weight <= 0) throw new ArgumentException("Weight must be greater than zero.");
        Weight = weight;
    }

    public void UpdateWeight(decimal weight, decimal extraPackingWeight) => UpdateWeight(weight + extraPackingWeight);
}
#endregion
#region Requirement 2
// 2 Create Abstract Members. Inside Shipment, add: abstract property decimal EstimatedCost, and
// abstract method void PrintShipment(). Each shipment type calculates its own estimated cost and
// prints its own information.
public abstract partial class Shipment
{
    public abstract decimal EstimatedCost { get; }

    public abstract void PrintShipment();
}
#endregion
#region Requirement 3
// 3 Update All Shipment Types. StandardShipment, ExpressShipment and InternationalShipment each
// inherit from the abstract Shipment class and implement EstimatedCost and PrintShipment() using
// their own calculation and output.
public partial class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination) { }

    public override decimal EstimatedCost => DeliveryFee + Weight * 5;

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

public partial class ExpressShipment : Shipment
{
    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
        DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (extraFee < 0) throw new ArgumentException("Extra fee cannot be negative.");
        ExtraFee = extraFee;
    }

    public decimal ExtraFee { get; }

    public override decimal EstimatedCost => DeliveryFee + Weight * 5 + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

public partial class InternationalShipment : Shipment
{
    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
        DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry)) throw new ArgumentException("Destination country cannot be empty.");
        if (customsFee < 0) throw new ArgumentException("Customs fee cannot be negative.");
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public string DestinationCountry { get; }
    public decimal CustomsFee { get; }

    public override decimal EstimatedCost => DeliveryFee + Weight * 5 + CustomsFee;

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine();
        Console.WriteLine($"Tracking Code        : {TrackingCode}");
        Console.WriteLine($"Destination Country  : {DestinationCountry}");
        Console.WriteLine($"Estimated Cost       : {EstimatedCost} EGP");
    }
}
#endregion
#region Requirement 4
// 4 Create ITrackable. An interface containing string GetTrackingStatus(). Every shipment type
// implements this interface. Example outputs: Shipment SH001 is Ready. / Shipment SH002 is Out for
// Delivery. / Shipment SH003 has been Delivered.
public interface ITrackable
{
    string GetTrackingStatus();
}

public partial class StandardShipment : ITrackable
{
    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";
}

public partial class ExpressShipment : ITrackable
{
    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";
}

public partial class InternationalShipment : ITrackable
{
    public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
}
#endregion
#region Requirement 5
// 5 Create IInsurable. An interface containing decimal CalculateInsurance(). StandardShipment: 5%
// of EstimatedCost. ExpressShipment: 8% of EstimatedCost. InternationalShipment: 12% of
// EstimatedCost.
public interface IInsurable
{
    decimal CalculateInsurance();
}

public partial class StandardShipment : IInsurable
{
    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}

public partial class ExpressShipment : IInsurable
{
    public decimal CalculateInsurance() => EstimatedCost * 0.08m;
}

public partial class InternationalShipment : IInsurable
{
    public decimal CalculateInsurance() => EstimatedCost * 0.12m;
}
#endregion
#region Requirement 6
// 6 Create DeliveryReport. PrintShipment(ITrackable shipment) prints the tracking status of any
// shipment. PrintInsurance(IInsurable shipment) prints the insurance cost of any shipment.
public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment) => Console.WriteLine(shipment.GetTrackingStatus());

    public static void PrintInsurance(IInsurable shipment) =>
        Console.WriteLine($"{shipment.GetType().Name} Insurance : {shipment.CalculateInsurance():N2} EGP");
}
#endregion
#region Requirement 7
// 7 Update DeliveryCenter. Reuse the existing DeliveryCenter. Add void PrintTrackingStatuses() - it
// loops through all shipments and prints their tracking status using the ITrackable interface.
public class DeliveryCenter
{
    private readonly List<Shipment> _shipments = new();

    public void AddShipment(Shipment shipment)
    {
        if (shipment is null) throw new ArgumentNullException(nameof(shipment));
        _shipments.Add(shipment);
    }

    public void PrintAllShipments()
    {
        foreach (Shipment shipment in _shipments)
        {
            shipment.PrintShipment();
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();
        }
    }

    public void PrintTrackingStatuses()
    {
        foreach (Shipment shipment in _shipments)
        {
            // Every shipment is ITrackable; the call is resolved per object at runtime.
            var trackable = (ITrackable)shipment;
            DeliveryReport.PrintShipment(trackable);
            Console.WriteLine();
        }
    }
}
#endregion
#region Requirement 8
// 8 Main() Checklist: a. Create one StandardShipment. b. Create one ExpressShipment. c. Create one
// InternationalShipment. d. Add all shipments to the DeliveryCenter. e. Print all shipment details.
// f. Print the tracking status of every shipment. g. Print the insurance cost of every shipment.
// h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.
// i. Store the shipment objects in an IInsurable[] array and print their insurance values.
internal class Program
{
    static void Main(string[] args)
    {
        var standard = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Alexandria", "Corniche", 12));
        var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 8), 30m);
        var international = new InternationalShipment("SH003", "Spare parts", 8m, 100m, new DeliveryAddress("Berlin", "Hauptstrasse", 5), "Germany", 120m);

        var center = new DeliveryCenter();
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        PrintSeparator();
        Console.WriteLine("Delivery Center");
        PrintSeparator();
        Console.WriteLine();

        center.PrintAllShipments();

        PrintSeparator();
        Console.WriteLine("Tracking Status");
        PrintSeparator();
        Console.WriteLine();
        center.PrintTrackingStatuses();

        PrintSeparator();
        Console.WriteLine("Insurance");
        PrintSeparator();
        Console.WriteLine();
        foreach (Shipment shipment in new Shipment[] { standard, express, international })
        {
            DeliveryReport.PrintInsurance((IInsurable)shipment);
            Console.WriteLine();
        }

        ITrackable[] trackables = { standard, express, international };
        IInsurable[] insurables = { standard, express, international };

        PrintSeparator();
        foreach (ITrackable trackable in trackables)
            Console.WriteLine(trackable.GetTrackingStatus());
        Console.WriteLine();
        foreach (IInsurable insurable in insurables)
            Console.WriteLine($"insurance : {insurable.CalculateInsurance():N2} EGP");

        PrintSeparator();
        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
    }

    static void PrintSeparator() => Console.WriteLine("==========================================");
}
#endregion
