using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Avalonia.Training.Tutorial.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Fahrenheit))]
    public partial string Celsius { get; set; } = "0";
    
    public string Fahrenheit
    {
        get
        {
            if (!double.TryParse(Celsius, CultureInfo.InvariantCulture, out var celsius)) return "0";
            
            var fahrenheit = celsius * (9d / 5d) + 32;
            return fahrenheit.ToString("0.0", CultureInfo.InvariantCulture);
        }
    }
}
