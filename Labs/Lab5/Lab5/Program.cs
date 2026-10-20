using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab5
{
    public enum VehicleType
    {
        Car = 1, Motorcycle = 2, Bicycle = 3, Exit = 4
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Lab 5: Fuel Efficiency 
            // Need a loop that calls CalculateMPG function
            // Prompt the user to select the desired vehicle type (car, motorcycle, or bicycle).

            int input = 0;
            string menu = "\n-= Main Menu =-\n\n" +
                "Select a desired vehicle type:\n" +
                "\t1. Car\n" +
                "\t2. Motorcycle\n" +
                "\t3. Bicycle\n" +
                "\t4. Exit\n\n" +
                "Choice: ";

            while (input != 4)
            {
                Console.Write(menu);
                if (int.TryParse(Console.ReadLine(), out input))
                {
                    if ((VehicleType)input != VehicleType.Exit)
                        try
                        {
                            Console.Write("Miles: "); double.TryParse(Console.ReadLine(), out double distance);
                            Console.Write("Gallons: "); double.TryParse(Console.ReadLine(), out double gallons);
                            Console.WriteLine($"Your {(VehicleType)input} did {CalculateMPG((VehicleType)input, distance, gallons).ToString("f2")} mpg");
                        }
                        catch (InvalidVehicleException invalidVehicle)
                        {
                            Console.WriteLine(invalidVehicle.Message);
                        }
                }
                else
                    Console.WriteLine("\n\n\t\t\t\t\t!!!!!!!!!!!!!!   Invalid input    !!!!!!!!!!!!!!\n\n\n\n\n");
            }
        }

        static double CalculateMPG(VehicleType vehicleType, double distanceTraveled, double fuelConsumed)
        {
            // CalculateMPG function that takes the vehicle type, distance traveled, and fuel consumed as input parameters.
            // The try block should contain the logic for MPG calculation (distance traveled divided by fuel consumed).
            // The catch block should handle potential exceptions such as:
            // FormatException: If the user enters non - numeric values for distance or fuel.
            // DivideByZeroException: If the user enters zero for the fuel consumed(division by zero).
            // In each catch block, display a user - friendly error message related to the vehicle type.For example, for a FormatException on a car, you could say "Invalid input for car mileage. Please enter numeric values for distance and gallons used."

            try
            {
                if (!Enum.IsDefined(typeof(VehicleType), vehicleType))
                    throw new InvalidVehicleException($"Invalid vehicle choice {vehicleType.ToString()}");

                if (vehicleType == VehicleType.Bicycle)
                    fuelConsumed = 0;

                return distanceTraveled / fuelConsumed;
            }
            catch (FormatException formatException)
            {
                Console.WriteLine($"{vehicleType.ToString()} User friendly message");
                throw;
            }
            catch (DivideByZeroException divideByZeroException)
            {
                Console.WriteLine($"{vehicleType.ToString()} User friendly message");
                throw;
            }
            catch (Exception exception)
            {
                Console.WriteLine($"{vehicleType.ToString()} User friendly message");
                throw;
            }

        }

    }

    //Implement a custom exception named InvalidVehicleException
    //The exception should include a constructor that accepts a string message explaining the error.Throw this exception from the CalculateMPG function if the user enters an invalid vehicle type.
    public class InvalidVehicleException : Exception
    {
        public InvalidVehicleException(string message) : base(message)
        {
        }
    }
}