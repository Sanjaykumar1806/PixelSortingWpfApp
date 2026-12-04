using System.Windows.Media;
using PixelSorter.App.Models;

namespace PixelSorter.App.ViewModels;

/// <summary>
/// Wraps a PixelColor model for display in the UI.
/// Exposes a SolidColorBrush for direct binding.
/// </summary>
public class PixelViewModel : ViewModelBase
{
    public PixelColor Model { get; }

    public SolidColorBrush Brush { get; }

    public string HueInfo => $"H: {Model.Hue:F1}°";

    public PixelViewModel(PixelColor model)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
        Brush = new SolidColorBrush(Color.FromRgb(model.R, model.G, model.B));
        Brush.Freeze(); // Freeze for performance & cross-thread access
    }
}
