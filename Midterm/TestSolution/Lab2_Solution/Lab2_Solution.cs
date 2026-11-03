// Define the base Vehicle class
public class Vehicle
{
  public string Make { get; set; }
  public string Model { get; set; }
  public string Color { get; set; }

  public Vehicle(string make, string model, string color)
  {
    Make = make;
    Model = model;
    Color = color;
  }

    public virtual void MakeSound()
    {
        Console.WriteLine($"{Make} {Model} makes a generic vehicle sound.");
    }
}

// Car subclass inherits from Vehicle
public class Car : Vehicle
{
  public int NumDoors { get; set; }

  public Car(string make, string model, string color, int numDoors) : base(make, model, color)
  {
    NumDoors = numDoors;
  }

  // Example method specific to Car
  public void Accelerate()
  {
    Console.WriteLine($"{Make} {Model} speeds up!");
  }
}

// Motorcycle subclass inherits from Vehicle
public class Motorcycle : Vehicle
{
  public int EngineSize { get; set; }

  public Motorcycle(string make, string model, string color, int engineSize) : base(make, model, color)
  {
    EngineSize = engineSize;
  }

  // Example method specific to Motorcycle (override)
  public override void MakeSound()
  {
    Console.WriteLine($"{Make} {Model} engine revs!");  // Override base class sound (optional)
  }
}

// Bicycle subclass inherits from Vehicle
public class Bicycle : Vehicle
{
  public string FrameMaterial { get; set; }

  public Bicycle(string make, string model, string color, string frameMaterial) : base(make, model, color)
  {
    FrameMaterial = frameMaterial;
  }

  // Example method specific to Bicycle
  public void Pedal()
  {
    Console.WriteLine($"{Make} {Model} pedals forward!");
  }
}

public class Program
{
  public static void Main(string[] args)
  {
    // Create Vehicle objects
    Car car1 = new Car("Ford", "Mustang", "red", 2);
    Motorcycle motorcycle1 = new Motorcycle("Honda", "CBR650R", "black", 650);
    Bicycle bicycle1 = new Bicycle("Schwinn", "Sierra", "blue", "aluminum");

    // Display Vehicle information
    Console.WriteLine($"Car: {car1.Make} {car1.Model} ({car1.Color}, {car1.NumDoors} doors)");
    Console.WriteLine($"Motorcycle: {motorcycle1.Make} {motorcycle1.Model} ({motorcycle1.Color}, {motorcycle1.EngineSize}cc)");
    Console.WriteLine($"Bicycle: {bicycle1.Make} {bicycle1.Model} ({bicycle1.Color}, {bicycle1.FrameMaterial} frame)");

    // Simulate Vehicle actions
    car1.Accelerate();
    motorcycle1.MakeSound();  // Call overridden method
    bicycle1.Pedal();
  }
}
