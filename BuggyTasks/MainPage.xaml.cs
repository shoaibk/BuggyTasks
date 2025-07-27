using Microsoft.Maui.Controls;

namespace BuggyTasks.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    async void OnGoToTaskList(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///tasklist"); 
    }

    async void OnGetLocation(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///LocationPage");
        }

    async void OnDeviceInfo(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///DeviceInfoPage");
    }

    async void OnAddTask(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///NewTaskPage");
    }
    
}