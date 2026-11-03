1. Project Setup:
Open your development environment (Visual Studio or Visual Studio for Mac) and create a new .NET MAUI project.
Choose a name for your application (e.g., "VehicleWorldMAUI").
Select a target platform (optional) or choose a "Blank Multi-platform App" template to target all platforms.
2. Folder Structure:
Familiarize yourself with the project structure. You'll find separate folders for the C# code (MainPage.cs) and the XAML UI definition (MainPage.xaml).
3. Modify MainPage.xaml:
XML
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2022/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             x:Class="VehicleWorldMAUI.MainPage">
  <StackLayout>
    <Picker x:Name="vehiclePicker" Title="Choose a Vehicle">
      <PickerItem Text="Car" />
      <PickerItem Text="Motorcycle" />
      <PickerItem Text="Bicycle" />
    </Picker>
    <Image x:Name="vehicleImage" Source="" />
    <Label x:Name="vehicleFactLabel" Text="" />
  </StackLayout>
</ContentPage>


4. Implement Data Binding and Logic (MainPage.cs):
C#
using MauiApp;
using Microsoft.Maui.Controls;

namespace VehicleWorldMAUI
{
    public partial class MainPage : ContentPage
    {
        private Dictionary<string, (string imageSource, string fact)> vehicleData;

        public MainPage()
        {
            InitializeComponent();

            vehicleData = new Dictionary<string, (string imageSource, string fact)>()
            {
                { "Car", ("car.png", "Cars were invented in the late 1800s!") },
                { "Motorcycle", ("motorcycle.png", "Motorcycles offer a thrilling riding experience!") },
                { "Bicycle", ("bicycle.png", "Bicycles are a healthy and eco-friendly way to travel!") }
            };
        }

        private void OnVehicleSelected(object sender, EventArgs e)
        {
            var selectedVehicle = vehiclePicker.SelectedIndex;
            var vehicleInfo = vehicleData.FirstOrDefault(x => x.Key == vehiclePicker.SelectedItem); // Get vehicle info based on selection

            if (vehicleInfo.Value != default) // Check if valid selection made
            {
                vehicleImage.Source = vehicleInfo.Value.imageSource;  // Update image source
                vehicleFactLabel.Text = vehicleInfo.Value.fact;        // Update fact text
            }
        }
    }
}


Explanation:
Dictionary: We define a dictionary named vehicleData to store information for each vehicle type. The key is the vehicle name ("Car", "Motorcycle", "Bicycle"), and the value is a tuple containing the image source filename and a fun fact about the vehicle.
Event Handler: The OnVehicleSelected function is triggered when the user selects a different vehicle in the Picker.
Data Retrieval: We use LINQ to efficiently retrieve the corresponding vehicle information from the dictionary based on the user's selection.
UI Updates: The code checks for a valid selection and then updates the Source property of the Image element and the Text property of the Label element with the retrieved image and fact, respectively.
5. Run the Application:
Build and run your application.
Choose a vehicle type from the picker and observe how the image and fact are dynamically displayed.
Bonus Challenge:
Expand the vehicleData dictionary to include more vehicle types and interesting facts.
Add a button that allows users to learn more about the chosen vehicle by opening a relevant website in the device's web browser. You can use the Launcher.OpenAsync method to achieve this functionality.
This solution provides a basic framework for the "Vehicle World" lab exercise. Feel free to customize the images, facts, and functionalities to further personalize your app and explore the capabilities of .NET MAUI!
