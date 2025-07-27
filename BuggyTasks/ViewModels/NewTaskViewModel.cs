using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using BuggyTasks.Models;

namespace BuggyTasks.ViewModels;

public partial class NewTaskViewModel : ObservableObject
{
    [ObservableProperty]
    string newTaskTitle = string.Empty;

    public ICommand AddTaskCommand { get; }

    public static List<TaskItem> SharedTasks { get; set; } = new List<TaskItem>
    {
        new TaskItem { Title = "Test Task 1" },
        new TaskItem { Title = "Test Task 2" }
    };

    public NewTaskViewModel()
    {
        AddTaskCommand = new RelayCommand(OnAddTask);
    }


    void OnAddTask()
    {
        if (!string.IsNullOrWhiteSpace(NewTaskTitle))
        {
            SharedTasks.Add(new TaskItem { Title = NewTaskTitle });
            
            Console.WriteLine($"Added task: {NewTaskTitle}");
            
            NewTaskTitle = string.Empty;
            
            Shell.Current.GoToAsync("///tasklist");
        }
    }
}