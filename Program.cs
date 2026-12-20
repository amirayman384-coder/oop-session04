namespace OOP_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Assignment 04 - Smart Delivery Management System
             *
             * ================= Part 01 : Theoretical Questions =================
             *
             * Q1 a) What is Abstraction in Object-Oriented Programming?
             *   Abstraction means showing only what is important (what an object does)
             *   and hiding the details of how it does it. In C# we do it with
             *   abstract classes and interfaces.
             *
             * Q1 b) Why is abstraction considered one of the four pillars of OOP?
             *   Because it reduces complexity, lets us program against a general contract
             *   instead of a specific class, and makes the code easier to extend and
             *   maintain (new types can be added without changing the code that uses them).
             *
             * Q2 a) What is the difference between an Abstract Class and an Interface?
             *   Abstract class: can have fields, constructors, normal methods and abstract
             *                   methods, and it can't be instantiated. A class inherits from
             *                   only one of it.
             *   Interface     : a contract of members only (no fields, no constructors).
             *                   A class can implement many interfaces.
             *
             * Q2 b) When would you choose an Interface instead of an Abstract Class?
             *   When unrelated classes must share the same ability (like ITrackable or
             *   IInsurable), or when the class needs more than one contract, because
             *   it can only inherit from one class.
             *
             * Q2 c) Can a class inherit from multiple abstract classes?
             *        Can it implement multiple interfaces?
             *   No, C# doesn't support multiple inheritance of classes, so a class
             *   inherits from only one abstract class. Yes, it can implement as many
             *   interfaces as it wants.
             */

            // ================= Part 02 : Practical =================
            // 8) Main() Checklist

            // a. Create one StandardShipment
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, "Cairo", "Tahrir St");

            // b. Create one ExpressShipment
            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, "Giza", "Haram St", 30);

            // c. Create one InternationalShipment
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, "Berlin", "Main St", "Germany", 100);

            DeliveryCenter center = new DeliveryCenter();

            // d. Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e. Print all shipment details
            center.PrintAllShipments();

            // f. Print the tracking status of every shipment
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            center.PrintTrackingStatuses();

            // g. Print the insurance cost of every shipment
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);

            // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Using ITrackable[]...");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable item in trackables)
            {
                DeliveryReport.PrintShipment(item);
            }

            // i. Store the shipment objects in an IInsurable[] array and print their insurance values
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Using IInsurable[]...");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable item in insurables)
            {
                DeliveryReport.PrintInsurance(item);
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }
    }
}