using System;

namespace Avalonia.Training.ToDo.Models;

public class TodoItem
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public bool IsCompleted { get; set; }
}