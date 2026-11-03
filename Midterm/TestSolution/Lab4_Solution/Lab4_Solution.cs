using System;

public class VehicleMPGCalculator
{
    static void Main(string[] args)
    {
        bool continueCalculation = true;

        while (continueCalculation)
        {
            try
            {
                // Get user input for vehicle type
                Console.WriteLine("Select vehicle type (car, motorcycle, bicycle): ");
                string vehicleType = Console.ReadLine().ToLower();

                // Get user input for distance and fuel consumed
                double distance, fuelConsumed;
                Console.WriteLine("Enter distance traveled (miles): ");
                distance = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter fuel consumed: ");
                fuelConsumed = double.Parse(Console.ReadLine());

                // Calculate MPG based on vehicle type
                double mpg = CalculateMPG(vehicleType, distance, fuelConsumed);

                // Display MPG result
                Console.WriteLine($"The {vehicleType}'s MPG is: {mpg:f2} miles per gallon");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Invalid input. Please enter numeric values.");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Cannot calculate MPG. Fuel consumed cannot be zero.");
            }
            catch (InvalidVehicleException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                // Optional: Clean up resources here (e.g., closing files)
            }

            // Ask user if they want to continue
            Console.WriteLine("\nCalculate MPG for another vehicle? (y/n): ");
            string userInput = Console.ReadLine().ToLower();
            continueCalculation = userInput == "y";
        }

        Console.WriteLine("Thank you for using the Vehicle MPG Calculator!");
    }

    static double CalculateMPG(string vehicleType, double distance, double fuelConsumed)
    {
        if (vehicleType == "car" || vehicleType == "motorcycle")
        {
            return distance / fuelConsumed;
        }
        else if (vehicleType == "bicycle")
        {
            // Bicycles don't use fuel, handle with custom exception
            throw new InvalidVehicleException("Bicycles don't consume fuel. MPG calculation not applicable.");
        }
        else
        {
            throw new InvalidVehicleException("Invalid vehicle type entered. Please choose car, motorcycle, or bicycle.");
        }
    }
}

public class InvalidVehicleException : Exception
{
    public InvalidVehicleException(string message) : base(message) { }
}
