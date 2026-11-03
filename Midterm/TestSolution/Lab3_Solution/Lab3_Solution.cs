using System;
using System.Collections.Generic;

// Class representing a generic vehicle with common properties
public class Vehicle
{
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }

    public Vehicle(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
    }

    public override string ToString()
    {
        return $"{Make} {Model} ({Year})";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // List to store vehicles in the dream garage
        List<Vehicle> dreamGarage = new List<Vehicle>();

        // Populate the dream garage with some initial vehicles
        dreamGarage.Add(new Car("Ford", "Mustang", 2023));
        dreamGarage.Add(new Motorcycle("Harley-Davidson", "Fat Bob", 2020));
        dreamGarage.Add(new Bicycle("Trek", "Emonda SLR", 2022));

        // Menu loop for garage management
        while (true)
        {
            Console.WriteLine("\nDream Garage Management System");
            Console.WriteLine("1. Add a Vehicle");
            Console.WriteLine("2. Remove a Vehicle");
            Console.WriteLine("3. View Garage Details");
            Console.WriteLine("4. Exit");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddVehicle(dreamGarage);
                    break;
                case "2":
                    RemoveVehicle(dreamGarage);
                    break;
                case "3":
                    ViewGarage(dreamGarage);
                    break;
                case "4":
                    Console.WriteLine("Exiting Dream Garage...");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    // Function to add a new vehicle to the garage
    static void AddVehicle(List<Vehicle> garage)
    {
        Console.WriteLine("\nAdd a New Vehicle:");
        Console.Write("Enter Vehicle Type (car, motorcycle, bicycle): ");
        string type = Console.ReadLine().ToLower();

        // Validate user input for vehicle type
        if (type != "car" && type != "motorcycle" && type != "bicycle")
        {
            Console.WriteLine("Invalid vehicle type. Please try again.");
            return;
        }

        Console.Write("Enter Make: ");
        string make = Console.ReadLine();

        Console.Write("Enter Model: ");
        string model = Console.ReadLine();

        Console.Write("Enter Year: ");
        int year = int.Parse(Console.ReadLine()); // Handle potential parsing errors

        // Create a new Vehicle object based on the chosen type
        Vehicle newVehicle;
        switch (type)
        {
            case "car":
                newVehicle = new Car(make, model, year);
                break;
            case "motorcycle":
                newVehicle = new Motorcycle(make, model, year);
                break;
            default:
                newVehicle = new Bicycle(make, model, year);
                break;
        }

        garage.Add(newVehicle);
        Console.WriteLine("Vehicle added successfully!");
    }

    // Function to remove a vehicle from the garage
    static void RemoveVehicle(List<Vehicle> garage)
    {
        Console.WriteLine("\nRemove a Vehicle:");
        Console.Write("Enter Make: ");
        string make = Console.ReadLine();

        Console.Write("Enter Model: ");
        string model = Console.ReadLine();

        // Search for the vehicle in the garage
        int index = garage.FindIndex(v => v.Make == make && v.Model == model);

        if (index != -1)
        {
            garage.RemoveAt(index);
            Console.WriteLine("Vehicle removed successfully!");
        }
        else
        {
            Console.WriteLine("Vehicle not found in your garage.");
        }
    }

    // Function to display details of all vehicles in the garage
    static void ViewGarage(List<Vehicle> garage)
    {
        Console.WriteLine("\nYour Dream Garage:");
        if (garage.Count == 0)
        {
            Console.WriteLine("Your garage is currently empty.");
        }
        else    
        {
            foreach (Vehicle vehicle in garage)
            {
                Console.WriteLine(vehicle); // Use Vehicle's ToString() for formatted output
            }
        }
    }
}

// Class representing a specific vehicle type (Car) with additional properties
public class Car : Vehicle
{
    public string EngineType { get; set; }

    public Car(string make, string model, int year, string engineType = "Gasoline") : base(make, model, year)
    {
        EngineType = engineType;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Engine: {EngineType}";
    }
}

// Class representing another specific vehicle type (Motorcycle) with additional properties
public class Motorcycle : Vehicle
{
    public int EngineSize { get; set; }

    public Motorcycle(string make, string model, int year, int engineSize = 0) : base(make, model, year)
    {
        EngineSize = engineSize;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Engine Size: {EngineSize}cc";
    }
}

// Class representing another specific vehicle type (Bicycle) with additional properties
public class Bicycle : Vehicle
{
    public string FrameMaterial { get; set; }
    public int NumberOfGears { get; set; }

    public Bicycle(string make, string model, int year, string frameMaterial = "Aluminum", int numberOfGears = 0) : base(make, model, year)
    {
        FrameMaterial = frameMaterial;
        NumberOfGears = numberOfGears;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Frame: {FrameMaterial} - Gears: {NumberOfGears}";
    }
}
