using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Training.ToDo.Models;

namespace Avalonia.Training.ToDo.Services;

public static class ToDoListFileService
{
    private static readonly string JsonFileName =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Avalonia.BaseToDo",
            "data.json");

    public static async Task SaveToFileAsync(IEnumerable<TodoItem> itemsToSave)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(JsonFileName)!);

        await using var fs = File.Create(JsonFileName);
        await JsonSerializer.SerializeAsync(fs, itemsToSave);
    }
    
    /// <summary>
    /// Loads the file from disc and returns the items stored inside
    /// </summary>
    /// <returns>An IEnumerable of items loaded or null in case the file was not found</returns>
    public static async Task<IEnumerable<TodoItem>?> LoadFromFileAsync()
    {
        try
        {
            await using var fs = File.OpenRead(JsonFileName);
            return await JsonSerializer.DeserializeAsync<IEnumerable<TodoItem>>(fs);
        }
        catch (Exception e) when (e is FileNotFoundException || e is DirectoryNotFoundException)
        {
            // In case the file was not found, we simply return null
            return null;
        }
    }
}