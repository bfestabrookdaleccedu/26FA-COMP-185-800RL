public static void Main(string[] args)
{
    using (var context = new GarageContext())
    {
        context.Database.EnsureCreated(); // Creates database if it doesn't exist

        var garageService = new GarageService(context);

        // Add some sample vehicles
        garageService.AddVehicle(new Car { Make = "Ford", Model = "Mustang", Year = 2023, NumDoors = 2, Transmission = "Manual" });
        garageService.AddVehicle(new Motorcycle { Make = "Honda", Model = "CBR650R", Year = 2020, EngineDisplacement = 649, HasABS = true });

        // Retrieve all vehicles
        var allVehicles = garageService.GetAllVehicles();
        Console.WriteLine("All Vehicles:");
        foreach (var vehicle in allVehicles)
        {
            Console.WriteLine($"{vehicle.Make} {vehicle.Model} ({vehicle.Year})");
        }

        // Additional functionalities (search by make, update vehicle details, etc.)
    }
}

public class GarageService
{
    private readonly GarageContext _context;

    public GarageService(GarageContext context)
    {
        _context = context;
    }

    public void AddVehicle(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        _context.SaveChanges();
    }

    public List<Vehicle> GetAllVehicles()
    {
        return _context.Vehicles.ToList();
    }

    public Vehicle GetVehicleById(int id)
    {
        return _context.Vehicles.Find(id);
    }

    public void UpdateVehicle(Vehicle vehicle)
    {
        _context.Vehicles.Update(vehicle);
        _context.SaveChanges();
    }

    public void DeleteVehicle(int id)
    {
        var vehicle = _context.Vehicles.Find(id);
        if (vehicle != null)
        {
            _context.Vehicles.Remove(vehicle);
            _context.SaveChanges();
        }
    }

    // Additional methods for specific vehicle types (Car, Motorcycle)
    public void AddCar(Car car)
    {
        _context.Cars.Add(car);
        _context.SaveChanges();
    }

    public List<Car> GetAllCars()
    {
        return _context.Cars.ToList();
    }

    // Similar methods for Motorcycles
}

public class Vehicle
{
    public int VehicleId { get; set; }
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
}

public class Car : Vehicle
{
    public int NumDoors { get; set; }
    public string Transmission { get; set; }
}

public class Motorcycle : Vehicle
{
    public int EngineDisplacement { get; set; }
    public bool HasABS { get; set; }
}

public class GarageContext : DbContext
{
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Motorcycle> Motorcycles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=localhost;Database=MyGarage;Trusted_Connection=True;"); // Replace with your connection string
    }
}
