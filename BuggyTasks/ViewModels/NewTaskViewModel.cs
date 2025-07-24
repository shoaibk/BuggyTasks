using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;

namespace BuggyTasks.ViewModels;

public partial class NewTaskViewModel : ObservableObject
{
    [ObservableProperty]
    string newTaskTitle = string.Empty;

    public ICommand AddTaskCommand { get; } 

    public NewTaskViewModel()
    {
        AddTaskCommand = new RelayCommand(OnAddTask);
    }

    async void OnAddTask()
    {
        // Simulate adding a task
        Console.WriteLine($"Added task: {NewTaskTitle}");

        await Shell.Current.GoToAsync("..");
        
    }
}