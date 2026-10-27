using System.Runtime.CompilerServices;

namespace Lab6_VehiclePriceTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 0;
            while (true)
            {
                /*Subscribe to the PriceUpdated event in the Main method.*/
                PriceUpdateEvent pue = new PriceUpdateEvent();
                Thread.Sleep(x += new Random().Next(-1000, 1000)); //nap for 1 entire second
                Console.WriteLine($"Your Vehicle Price is: {(x).ToString("c")  }");
            }
        }
    }
}
