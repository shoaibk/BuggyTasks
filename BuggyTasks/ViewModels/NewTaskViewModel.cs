using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using System;

namespace BuggyTasks.ViewModels
{
    public partial class NewTaskViewModel : ObservableObject
    {
        [ObservableProperty]
        string newTaskTitle;

        public ICommand AddTaskCommand { get; }

        public NewTaskViewModel()
        {
            AddTaskCommand = new RelayCommand(OnAddTask);
        }

        void OnAddTask()
        {
            // Add to the shared task list
            TaskListViewModel.Instance.AddTask(NewTaskTitle);

            Console.WriteLine($"Added task: {NewTaskTitle}");
            NewTaskTitle = string.Empty;
        }
    }
}