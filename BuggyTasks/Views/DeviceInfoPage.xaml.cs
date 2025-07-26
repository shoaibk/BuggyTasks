using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using BuggyTasks.ViewModels;

namespace BuggyTasks.Views;

public partial class DeviceInfoPage : ContentPage
{
    public DeviceInfoPage()
    {
        InitializeComponent();
        BindingContext = new DeviceInfoViewModel();
    }
}