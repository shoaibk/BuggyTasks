using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Devices;

namespace BuggyTasks.ViewModels;

public partial class DeviceInfoViewModel : ObservableObject
{
    [ObservableProperty]
    private string model;
    [ObservableProperty]
    private string manufacturer;
    [ObservableProperty]
    private string name;
    [ObservableProperty]
    private string platform;
    [ObservableProperty]
    private string version;
    [ObservableProperty]
    private string idiom;
    [ObservableProperty]
    private string deviceType;

    public DeviceInfoViewModel()
    {
        Model = $"Model: {DeviceInfo.Current.Model}";
        Manufacturer = $"Manufacturer: {DeviceInfo.Current.Manufacturer}";
        Name = $"Name: {DeviceInfo.Current.Name}";
        Platform = $"Platform: {DeviceInfo.Current.Platform}";
        Version = $"OS Version: {DeviceInfo.Current.Version}";
        Idiom = $"Idiom: {DeviceInfo.Current.Idiom}";
        DeviceType = $"Device Type: {DeviceInfo.Current.DeviceType}";
    }
}