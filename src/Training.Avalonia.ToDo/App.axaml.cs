using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Training.Avalonia.ToDo.Services;
using Training.Avalonia.ToDo.ViewModels;
using Training.Avalonia.ToDo.Views;

namespace Training.Avalonia.ToDo;

public partial class App : Application
{
    private readonly MainViewModel _mainViewModel = new MainViewModel();
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public async override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = _mainViewModel,
            };

            desktop.ShutdownRequested += DesktopOnShutdownRequested;
        }

        base.OnFrameworkInitializationCompleted();
        await InitMainViewModelAsync();
    }

    private bool _canClose;

    private async void DesktopOnShutdownRequested(object? sender, ShutdownRequestedEventArgs e)
    {
        e.Cancel = !_canClose;

        if (_canClose) return;
        
        var itemsToSave = _mainViewModel.TodoItems.ToArray();
        try
        {
            await ToDoListFileService.SaveToFileAsync(itemsToSave);
        }
        finally
        {
            // Set _canClose to true and Close this Window again
            _canClose = true;
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.ShutdownRequested -= DesktopOnShutdownRequested;
                desktop.Shutdown();
            }
        }

    }
    
    private async Task InitMainViewModelAsync()
    {
        var itemsLoaded = await ToDoListFileService.LoadFromFileAsync();

        if (itemsLoaded is not null)
        {
            foreach (var item in itemsLoaded)
            {
                _mainViewModel.TodoItems.Add(item);
            }
        }
    }
}