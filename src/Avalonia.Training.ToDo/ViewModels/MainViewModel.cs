using System;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Training.ToDo.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.Training.ToDo.ViewModels;

public partial class MainViewModel : ViewModelBase
{
   
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddNewItemCommand))]
    public partial string TodoItemField { get; set; } = string.Empty;

    public ObservableCollection<TodoItem> TodoItems { get; } = [];

    public MainViewModel()
    {
        if (Design.IsDesignMode)
        {
            TodoItems = [
                new TodoItem { Id = Guid.NewGuid(), Title = "Learn Avalonia", IsCompleted = false },
                new TodoItem { Id = Guid.NewGuid(), Title = "Finish the basic Avalonia Tutorial", IsCompleted = true },
                new TodoItem { Id = Guid.NewGuid(), Title = "Build a Todo App", IsCompleted = false },
                new TodoItem { Id = Guid.NewGuid(), Title = "Build a Music App", IsCompleted = false },
            ];
        }
    }
    
    [RelayCommand]
    private void RemoveItem(TodoItem item)
    {
        TodoItems.Remove(item);
    }
    
    [RelayCommand(CanExecute = nameof(CanCreate))]
    private void AddNewItem()
    {
        if (string.IsNullOrWhiteSpace(TodoItemField)) return;
        
        TodoItems.Add(new TodoItem { Id = Guid.NewGuid(), Title = TodoItemField });
        TodoItemField = string.Empty;
    }

    public bool CanCreate() => !string.IsNullOrWhiteSpace(TodoItemField);
}
