using System;

class VehicleStats
{
    static void Main(string[] args)
    {
        // Declare variables for user input
        string vehicleType;
        int engineSize = 0;
        int wheels;
        float fuelEfficiency = 0.0f;

        // Get vehicle type from user
        Console.WriteLine("Enter vehicle type (Car, Motorcycle, Bicycle): ");
        vehicleType = Console.ReadLine();

        // Get engine size (if applicable)
        if (vehicleType == "Car" || vehicleType == "Motorcycle")
        {
            Console.WriteLine("Enter engine size (cubic centimeters): ");
            engineSize = Convert.ToInt32(Console.ReadLine());
        }

        // Get number of wheels
        Console.WriteLine("Enter number of wheels: ");
        wheels = Convert.ToInt32(Console.ReadLine());

        // Get fuel efficiency (if applicable)
        if (vehicleType == "Car" || vehicleType == "Motorcycle")
        {
            Console.WriteLine("Enter fuel efficiency (miles per gallon for Car, kilometers per liter for Motorcycle): ");
            fuelEfficiency = Convert.ToSingle(Console.ReadLine());
        }

        // Calculate and display results based on vehicle type
        if (vehicleType == "Car" || vehicleType == "Motorcycle")
        {
            // Prompt for distance and calculate fuel cost
            Console.WriteLine("Enter distance traveled (float): ");
            float distance = Convert.ToSingle(Console.ReadLine());
            float totalCost = distance * fuelEfficiency;
            Console.WriteLine($"Total fuel cost for {distance} units: {totalCost}");
        }
        else if (vehicleType == "Bicycle")
        {
            // Prompt for time and distance, calculate average speed
            Console.WriteLine("Enter time spent cycling (float): ");
            float time = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine("Enter distance covered (float): ");
            float distance = Convert.ToSingle(Console.ReadLine());
            float averageSpeed = distance / time;
            Console.WriteLine($"Average speed: {averageSpeed} units per hour");
        }
        else
        {
            Console.WriteLine("Invalid vehicle type entered.");
        }
    }
}
