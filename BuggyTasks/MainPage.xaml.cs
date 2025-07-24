using Microsoft.Maui.Controls;
using System;

namespace BuggyTasks.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        async void OnGoToTaskList(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("tasklist");
        }

        async void OnAddTask(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("newtask");
        }

        async void OnGetLocation(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("location");
        }

        async void OnDeviceInfo(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("deviceinfo");
        }
    }
}