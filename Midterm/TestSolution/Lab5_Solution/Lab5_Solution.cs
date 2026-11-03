using System;

public delegate void VehicleUpdateDelegate(); // Delegate for price updates

class VehiclePriceTracker
{
    public event VehicleUpdateDelegate PriceUpdated; // Event to notify display

    private decimal carPrice = 20000; // Initial car price
    private decimal motorcyclePrice = 12000; // Initial motorcycle price
    private decimal bicyclePrice = 500; // Initial bicycle price

    public void Start()
    {
        while (true)
        {
            UpdateCarPrice();
            UpdateMotorcyclePrice();
            UpdateBicyclePrice();

            PriceUpdated?.Invoke(); // Raise event if subscribers exist

            System.Threading.Thread.Sleep(1000); // Simulate 1 second delay
        }
    }

    private void UpdateCarPrice()
    {
        decimal change = Convert.ToDecimal(new Random().NextDouble());
        carPrice += change;
    }

    private void UpdateMotorcyclePrice()
    {
        decimal change = Convert.ToDecimal(new Random().NextDouble());
        motorcyclePrice += change;
    }

    private void UpdateBicyclePrice()
    {
        decimal change = Convert.ToDecimal(new Random().NextDouble());
        bicyclePrice += change;
    }
}

class VehiclePriceDisplay
{
    public VehiclePriceDisplay(VehiclePriceTracker tracker)
    {
        tracker.PriceUpdated += OnPriceUpdate; // Subscribe to event
    }

    private void OnPriceUpdate()
    {
        Console.WriteLine($"Car: ${carPrice:F2}");
        Console.WriteLine($"Motorcycle: ${motorcyclePrice:F2}");
        Console.WriteLine($"Bicycle: ${bicyclePrice:F2}");
        Console.WriteLine(); // Add a newline for better formatting
    }
}

class Program
{
    static void Main(string[] args)
    {
        VehiclePriceTracker tracker = new VehiclePriceTracker();
        VehiclePriceDisplay display = new VehiclePriceDisplay(tracker);

        tracker.Start(); // Begin price simulations
    }
}
