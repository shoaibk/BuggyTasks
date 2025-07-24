using Microsoft.Maui.Controls;

namespace BuggyTasks
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Optional: if using flyout-style navigation or modal routes, use this instead
            // Routing.RegisterRoute("newtask", typeof(Views.NewTaskPage));
            // Routing.RegisterRoute("tasklist", typeof(Views.TaskListPage));
            // Routing.RegisterRoute("location", typeof(Views.LocationPage));
            // Routing.RegisterRoute("deviceinfo", typeof(Views.DeviceInfoPage));
        }
    }
}