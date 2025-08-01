using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace BuggyTasks.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    async void OnGetLocation(object sender, EventArgs e)
    {
       
        await Shell.Current.GoToAsync("location");
    }

    async void OnGoToTaskList(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("tasklist"); 
    }

    async void OnAddTask(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("NewTaskPage");
    }

    async void OnDeviceInfo(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("deviceinfopage");
    }
}
