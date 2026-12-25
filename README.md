# GN50-C#OOP04

## Source

OOP Assignment 04

## What this assignment covers

Shipment becomes an abstract class with an abstract EstimatedCost and an abstract PrintShipment, concrete shipments supply their own cost formula, and the ITrackable and IInsurable interfaces separate the two extra capabilities. DeliveryReport and DeliveryCenter then work through the interfaces, not the concrete types.

**The answers are on the `Assignment` branch.** `main` holds the project scaffolding only;
the pull request from `Assignment` into `Dev` is where the review happens.

Assignment 04 - Smart Delivery Management System (abstraction, abstract classes, interfaces). Builds on Assignment 03 (GN50-C#OOP03): every member and validation rule from that project is kept.

`Program.cs` holds every answer inside a `#region` block with the assignment's own text above it.
`main` carries the project scaffolding, `Dev` is the working base, and the answers are committed on
`Assignment`, one commit per requirement, with a pull request from `Assignment` into `Dev`.

Build and run:

```
dotnet run
```

## Part 01 - Theory answers

### Q1 Abstraction

**a) What is Abstraction in Object-Oriented Programming?**
Abstraction is keeping the part a caller needs and hiding the part that makes it work. In this
assignment `Shipment` says a shipment has a tracking code, a weight, a cost and a way to print
itself, and it never says how the cost is calculated. Each shipment type fills that in. The caller
works with "a shipment" and does not need to know whether the cost came from a flat rate, an extra
fee or customs.

**b) Why is abstraction one of the four pillars of OOP?**
Because it is what lets a program survive change. Once `Main` depends on `Shipment`, `ITrackable`
and `IInsurable` rather than on the three concrete classes, adding a fourth shipment type touches no
existing call site. The other three pillars lean on it too: encapsulation hides the internals that
abstraction promises not to expose, inheritance is how a type inherits the abstract shape, and
polymorphism is what makes the abstract call resolve to the right implementation at runtime.

### Q2 Abstract Classes vs Interfaces

**a) What is the difference between an Abstract Class and an Interface?**
An abstract class is a class: it can hold fields and state, it can have a constructor, and it can mix
finished members with members that derived types must supply. A class can inherit only one of them.
An interface is a contract: it declares what a type can do and carries no state, and a class can
implement as many interfaces as it likes. In this project `Shipment` is the abstract class because
every shipment shares the same fields and validation; `ITrackable` and `IInsurable` are interfaces
because tracking and insurance are capabilities that could be added to anything.

**b) When would you choose an Interface instead of an Abstract Class?**
When the thing you are describing is a capability rather than a family. `PrintTrackingStatuses()`
only needs "something that can report a tracking status", so it takes `ITrackable` and works with
shipments today and with a drone or a courier tomorrow. You also choose an interface when the type
already has a base class, since C# allows only one parent class.

**c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?**
It cannot inherit from more than one class, abstract or not. It can implement any number of
interfaces, which is exactly why this assignment gives the shipments two of them: `StandardShipment`
implements both `ITrackable` and `IInsurable` without giving up its single base class.
