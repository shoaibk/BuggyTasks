using BuggyTasks.ViewModels;


namespace BuggyTasks.Views;

public partial class TaskListPage : ContentPage
{
    private TaskListViewModel viewModel;
    public TaskListPage()
    {
        InitializeComponent();

        viewModel = new TaskListViewModel();
        BindingContext = viewModel;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        viewModel.RefreshTasks();
    }
}