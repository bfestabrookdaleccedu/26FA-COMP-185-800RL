/*
 * Implement VehiclePriceTracker:
Define the Start method that simulates the price fluctuation.
Use a Random object to generate random price changes.
double change = new Random().NextDouble();
Implement the PriceUpdated event and delegate.
*/

namespace Lab6_VehiclePriceTracker
{
    internal class VehiclePriceTracker
    {
        private void Start() 
        {
            double change = new Random().NextDouble();
        }

        private void PriceUpdated()
        {

        }

    }
}
