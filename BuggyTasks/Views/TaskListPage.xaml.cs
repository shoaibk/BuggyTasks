using BuggyTasks.ViewModels;

namespace BuggyTasks.Views;

public partial class TaskListPage : ContentPage
{
    public TaskListPage()
    {
        InitializeComponent();
        BindingContext = TaskListViewModel.Instance;
    }
}