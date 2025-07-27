using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BuggyTasks.Models;

namespace BuggyTasks.ViewModels;

public partial class TaskListViewModel : ObservableObject
{
    public ObservableCollection<TaskItem> Tasks { get; set; }

    public TaskListViewModel()
    {
        Tasks = new ObservableCollection<TaskItem>(NewTaskViewModel.SharedTasks);
    }

    public void RefreshTasks()
    {
        Tasks.Clear();
        foreach (var task in NewTaskViewModel.SharedTasks)
        {
            Tasks.Add(task);
        }
    }
}