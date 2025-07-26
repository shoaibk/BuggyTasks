using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using BuggyTasks.Models;

namespace BuggyTasks.ViewModels;

public partial class NewTaskViewModel : ObservableObject
{
    [ObservableProperty]
    string newTaskTitle;

    public ICommand AddTask { get; } 

    public NewTaskViewModel()
    {
        AddTask = new RelayCommand(OnAddTask, CheckAddTask);
    }

    partial void OnNewTaskTitleChanged(string value)
    {
        (AddTask as RelayCommand)?.NotifyCanExecuteChanged();
    }

    void OnAddTask()
    {
        if (!string.IsNullOrWhiteSpace(NewTaskTitle))
        {
            var newTask = new TaskItem { Title = NewTaskTitle };
            TaskListViewModel.SharedTasks.Add(newTask);
            NewTaskTitle = string.Empty;
        }
    }

    bool CheckAddTask()
    {
        var addedTask = !string.IsNullOrWhiteSpace(NewTaskTitle);
        return addedTask;
    }
}