using Garage;
using System.Reflection.Metadata.Ecma335;

namespace GarageTest
{
    [TestClass]
    public sealed class GarageTest
    {
        [TestMethod]
        public void AddVehicle_ValidVehicle_AddsToGarage()
        {
            //Arrange
            var garage = new Garage.Garage();
            var vehicle = new Garage.Vehicle();

            //Act
            garage.AddVehicle(vehicle);

            //Assert
            Assert.AreEqual(1, garage.count);
        }

        [TestMethod]
        public void AddVehicle_ThrowsArgumentNullException()
        {
            //Arrange
            var garage = new Garage.Garage();
            Vehicle vehicle = null;

            //Act/Assert
            Assert.Throws<ArgumentNullException>(() => garage.AddVehicle(vehicle));
        }
    }
}
