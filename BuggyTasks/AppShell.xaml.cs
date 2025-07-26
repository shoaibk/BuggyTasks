using BuggyTasks.Views;
using Microsoft.Maui.Controls;

namespace BuggyTasks;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        // Only one routes registered, you may have more to add
        Routing.RegisterRoute("tasklist", typeof(TaskListPage));
        Routing.RegisterRoute("NewTaskPage", typeof(NewTaskPage));
        Routing.RegisterRoute("LocationPage", typeof(LocationPage));
        Routing.RegisterRoute("DeviceInfoPage", typeof(DeviceInfoPage));
    }
}