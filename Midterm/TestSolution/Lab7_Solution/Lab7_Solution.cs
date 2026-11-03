// Define the base Vehicle class
public class Vehicle
{
    public string Make { get; set; }
    public string Model { get; set; }
}

// Define derived class Car with additional property
public class Car : Vehicle
{
    public int Year { get; set; }
}

// Define derived class Motorcycle with additional property
public class Motorcycle : Vehicle
{
    public string Type { get; set; }
}

// Define derived class Bicycle with additional property
public class Bicycle : Vehicle
{
    public string Material { get; set; }
}

// Define the Generic Garage class
public class GenericGarage<T> where T : Vehicle // Restrict T to inherit from Vehicle
{
    private List<T> vehicles;

    public GenericGarage()
    {
        vehicles = new List<T>();
    }

    public void AddVehicle(T vehicle)
    {
        if (!vehicles.Contains(vehicle)) // Check for existing vehicle (bonus challenge)
        {
            vehicles.Add(vehicle);
            Console.WriteLine($"Added {vehicle.Make} {vehicle.Model} to the garage.");
        }
        else
        {
            Console.WriteLine($"{vehicle.Make} {vehicle.Model} already exists in the garage.");
        }
    }

    public void RemoveVehicle(string make, string model)
    {
        T vehicleToRemove = vehicles.Find(v => v.Make == make && v.Model == model);
        if (vehicleToRemove != null)
        {
            vehicles.Remove(vehicleToRemove);
            Console.WriteLine($"Removed {make} {model} from the garage.");
        }
        else
        {
            Console.WriteLine($"Vehicle with make '{make}' and model '{model}' not found.");
        }
    }

    public void DisplayVehicles()
    {
        if (vehicles.Count == 0)
        {
            Console.WriteLine("The garage is empty.");
        }
        else
        {
            Console.WriteLine("Vehicles in the garage:");
            foreach (T vehicle in vehicles)
            {
                Console.WriteLine($"- {vehicle.Make} {vehicle.Model}");
                // Access additional properties based on vehicle type (bonus challenge)
                if (vehicle is Car car)
                {
                    Console.WriteLine($"  Year: {car.Year}");
                }
                else if (vehicle is Motorcycle motorcycle)
                {
                    Console.WriteLine($"  Type: {motorcycle.Type}");
                }
                else if (vehicle is Bicycle bicycle)
                {
                    Console.WriteLine($"  Material: {bicycle.Material}");
                }
            }
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        GenericGarage<Vehicle> garage = new GenericGarage<Vehicle>(); // Garage for any Vehicle

        // Add vehicles
        garage.AddVehicle(new Car { Make = "Ford", Model = "Mustang", Year = 2023 });
        garage.AddVehicle(new Motorcycle { Make = "Harley-Davidson", Model = "Street Glide", Type = "Cruiser" });
        garage.AddVehicle(new Bicycle { Make = "Schwinn", Model = "Sierra", Material = "Aluminum" });
        garage.AddVehicle(new Car { Make = "Ford", Model = "Mustang", Year = 2023 }); // Duplicate (bonus check)

        // Remove a vehicle
        garage.RemoveVehicle("Harley-Davidson", "Street Glide");
        garage.RemoveVehicle("Honda", "Civic"); // Not found

        // Display vehicles
        garage.DisplayVehicles();
    }
}
