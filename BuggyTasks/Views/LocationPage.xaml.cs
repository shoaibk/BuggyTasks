using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;

namespace BuggyTasks.Views;

public partial class LocationPage : ContentPage
{
    public LocationPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = GetLocationAsync(); 
    }

    private async void OnGetLocationClicked(object sender, EventArgs e)
    {
        await GetLocationAsync();
    }

    private async Task GetLocationAsync()
    {
        try
        {
            var location = await Geolocation.GetLastKnownLocationAsync();
            if (location != null)
            {
                var locationText = $"Lat: {location.Latitude}, Long: {location.Longitude}";
                LocationLabel.Text = locationText;
                Console.WriteLine(locationText);

            }
            else
            {
                LocationLabel.Text = "Unable to get location";
            }
        }
        catch (Exception ex)
        {

            LocationLabel.Text = $"Error: {ex.Message}";
        }

    }
}