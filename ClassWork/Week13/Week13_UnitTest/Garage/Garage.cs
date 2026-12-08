namespace Garage
{
    public class Program
    {
        public static void Main(string[] args)
        {
        }
    }

    public class Garage
    {
        private List<Vehicle> _list = new();
        public int count => _list.Count;

        public void AddVehicle(Vehicle v)
        {
            if (v == null)
                throw new ArgumentNullException();
            
            _list.Add(v);
        }
    }
    public class Vehicle
    {

    }
}
