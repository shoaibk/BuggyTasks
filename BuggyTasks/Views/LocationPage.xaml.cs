using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;

namespace BuggyTasks.Views;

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
        var location = await Geolocation.GetLastKnownLocationAsync(); 

        if (location != null)
        {
            Console.WriteLine($"Lat: {location.Latitude}, Long: {location.Longitude}");
        }
        else
        {
            Console.WriteLine("Location not available.");
        }
    }

}