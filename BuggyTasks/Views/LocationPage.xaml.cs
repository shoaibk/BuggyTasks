using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using System;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;

namespace BuggyTasks.Views
{
    public partial class LocationPage : ContentPage
    {
        public LocationPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await GetLocation();
        }

        private async Task GetLocation()
        {
            try
            {
                var location = await Geolocation.GetLastKnownLocationAsync();

                if (location != null)
                {
                    LatitudeLabel.Text = $"Latitude: {location.Latitude}";
                    LongitudeLabel.Text = $"Longitude: {location.Longitude}";
                }
                else
                {
                    LatitudeLabel.Text = "Latitude: Not available";
                    LongitudeLabel.Text = "Longitude: Not available";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Unable to get location: {ex.Message}", "OK");
            }
        }
    }
}