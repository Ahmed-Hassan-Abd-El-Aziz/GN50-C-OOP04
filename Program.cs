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
