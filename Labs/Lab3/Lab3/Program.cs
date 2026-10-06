/*
 * 
Create Vehicle Objects:
In your main program, create instances (objects) of the Car, Motorcycle, and Bicycle classes.
Assign values to the object properties specific to each vehicle (e.g., car1.make = "Ford"; car1.model = "Mustang"; car1.color = "red";).
Bonus Challenge (10 pts extra credit):

Implement a makeSound() method in the Vehicle class (or a more specific parent class if you create one) and override it in the subclasses to provide the unique sound of each vehicle (e.g., "Car engine roars", "Motorcycle engine revs", "Bicycle bell rings").
*/

namespace Lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle myCar = new Car("Ford", "Escape", "White", 4);
            Vehicle MyOtherCar = new Car(make: "Ford", color: "Green", numDoors: 99, model: "Yes");
            Console.WriteLine(myCar);
        }
    }

    /*
     * Define the Vehicle Class:
        Create a new class named Vehicle.
        Include the following properties (data) in the Vehicle class:
          make (string): The vehicle's manufacturer (e.g., "Ford", "Honda").
          model (string): The specific model of the vehicle (e.g., "Mustang", "CBR650R").
          color (string): The vehicle's color.
        Include a constructor in the Vehicle class that takes the make, model, and color as parameters.
    */

    public abstract class Vehicle
    {
        public string Make { get; set; } //The vehicle's manufacturer (e.g., "Ford", "Honda").
        public string Model { get; set; } //The specific model of the vehicle (e.g., "Mustang", "CBR650R").
        public string Color { get; set; } //The vehicle's color.
        public Vehicle(string make, string model, string color)
        {
            Make = make;
            Model = model;
            Color = color;
        }
    }

    /*
     * Create Subclasses for Specific Vehicles:
Car: Maybe a numDoors (int) property.
Motorcycle: Maybe an engineSize (int) property.
Bicycle: Maybe a frameMaterial (string) property (e.g., "aluminum", "steel").
Create three subclasses: Car, Motorcycle, and Bicycle.
Make each subclass inherit from the Vehicle class.
Add specific properties to each subclass:
Consider overriding the Vehicle constructor in the subclasses to provide default values for inherited properties or set specific values for subclass properties.
    */

    public class Car : Vehicle 
    {
        private int _numDoors;
        public int numDoors { get { return _numDoors;  } set { _numDoors = value; } }

        public Car(string make, string model, string color, int numDoors) : base(make, model, color)
        { 
            this.numDoors = numDoors;
        }

        public override string ToString()
        {
            return $"This car is a {Color} {Make} {Model} with {numDoors} doors.";
        }
    }
    /*public class Motorcycle : Vehicle 
    {
        public int engineSize { get; set; }
    }
    public class Bicycle : Vehicle 
    {
        public string frameMaterial { get; set; }
    }*/
}
