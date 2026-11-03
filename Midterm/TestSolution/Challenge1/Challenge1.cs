using System;

public class TriangleAreaCalculator
{
  public static void Main(string[] args)
  {
    // Get base and height from user
    double baseValue, heightValue;

    Console.WriteLine("Enter the base of the triangle:");
    while (!double.TryParse(Console.ReadLine(), out baseValue))
    {
      Console.WriteLine("Invalid input. Please enter a number:");
    }

    Console.WriteLine("Enter the height of the triangle:");
    while (!double.TryParse(Console.ReadLine(), out heightValue))
    {
      Console.WriteLine("Invalid input. Please enter a number:");
    }

    // Calculate area using the formula
    double area = (baseValue * heightValue) / 2;

    // Display the area
    Console.WriteLine($"The area of the triangle is: {area}");
  }
}
