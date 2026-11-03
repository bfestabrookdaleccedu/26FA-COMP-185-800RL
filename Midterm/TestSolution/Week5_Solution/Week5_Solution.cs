using System;
using System.Threading;

// ### Step 1: Create a custom EventArgs class to pass the price data ###
// This is the standard way to send data with an event.
public class CarPriceUpdateEventArgs : EventArgs
{
    // A public property to hold the new price. 'init' makes it read-only after creation.
    public decimal NewPrice { get; init; }

    public CarPriceUpdateEventArgs(decimal newPrice)
    {
        NewPrice = newPrice;
    }
}

// ### Step 2: Define a delegate for the event ###
// This sets the "signature" for any method that wants to subscribe to the event.
// It must accept an 'object' (the sender) and our custom EventArgs.
public delegate void VehicleUpdateDelegate(object sender, CarPriceUpdateEventArgs e);

// ### Step 3: Implement the VehiclePriceTracker (the "Publisher") ###
// This class is responsible for tracking the price and raising the event when it changes.
public class VehiclePriceTracker
{
    // The event that other classes can subscribe to.
    public event VehicleUpdateDelegate PriceUpdated;

    private decimal _carPrice = 20000m; // Initial car price (use 'm' for decimal)
    private readonly Random _random = new Random(); // Use one instance for better randomness

    // This method starts the simulation loop.
    public void Start()
    {
        while (true)
        {
            // Update the car's price with a small random change.
            // NextDouble() returns a value between 0.0 and 1.0.
            decimal change = (decimal)(_random.NextDouble() * 100 - 50); // Fluctuate between -50 and +50
            _carPrice += change;

            // Raise the event to notify subscribers.
            // The ?.Invoke() is a safe way to call it, ensuring it's not null.
            // We pass 'this' as the sender and the new price inside our EventArgs.
            PriceUpdated?.Invoke(this, new CarPriceUpdateEventArgs(_carPrice));

            // Pause for 1 second before the next update.
            Thread.Sleep(1000);
        }
    }
}

// ### Step 4: Implement the VehiclePriceDisplay (the "Subscriber") ###
// This class listens for the event and acts on it (in this case, by printing to the console).
public class VehiclePriceDisplay
{
    // The constructor takes the tracker so it can subscribe to its event.
    public VehiclePriceDisplay(VehiclePriceTracker tracker)
    {
        // Subscribe our 'OnPriceUpdate' method to the 'PriceUpdated' event.
        // Now, whenever PriceUpdated is raised, OnPriceUpdate will be called automatically.
        tracker.PriceUpdated += OnPriceUpdate;
    }

    // This is the event handler method. Its signature must match the delegate.
    private void OnPriceUpdate(object sender, CarPriceUpdateEventArgs e)
    {
        // Clear the previous line and display the new price from the event data.
        // The :F2 formats the decimal to two places (e.g., 20015.73).
        Console.Write($"\rCurrent Car Price: ${e.NewPrice:F2}   "); 
    }
}

// ### Step 5: The Main Method to run the program ###
class Program
{
    static void Main(string[] args)
    {
        // 1. Create an instance of the class that publishes the event.
        VehiclePriceTracker tracker = new VehiclePriceTracker();

        // 2. Create an instance of the class that subscribes to the event.
        VehiclePriceDisplay display = new VehiclePriceDisplay(tracker);

        // 3. Start the process. The tracker will now begin updating the price
        //    and the display will automatically react to each update.
        Console.WriteLine("Starting vehicle price simulation. Press Ctrl+C to exit.");
        tracker.Start();
    }
}