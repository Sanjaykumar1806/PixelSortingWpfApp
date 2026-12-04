using System.Collections.ObjectModel;
using System.Windows.Input;
using PixelSorter.App.Commands;
using PixelSorter.App.Models;
using PixelSorter.App.Services;

namespace PixelSorter.App.ViewModels;

/// <summary>
/// Main ViewModel — coordinates pixel generation and sorting.
/// Follows MVVM: no UI references, fully testable.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly IPixelGeneratorService _generator;
    private readonly IPixelSorterService _sorter;

    public const int PixelColumns = 100;
    public const int PixelRows = 100;
    public const int PixelCount = PixelColumns * PixelRows;

    private string _statusText = "Press \"Random Colors\" to fill the canvas.";
    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    private bool _hasPixels;
    public bool HasPixels
    {
        get => _hasPixels;
        private set => SetProperty(ref _hasPixels, value);
    }

    private bool _isSorted;
    public bool IsSorted
    {
        get => _isSorted;
        private set => SetProperty(ref _isSorted, value);
    }

    /// <summary>Flat ordered list of pixel view-models bound to the UniformGrid.</summary>
    public ObservableCollection<PixelViewModel> Pixels { get; } = new();

    public ICommand GenerateRandomCommand { get; }
    public ICommand SortByHueCommand { get; }

    public MainViewModel(IPixelGeneratorService generator, IPixelSorterService sorter)
    {
        _generator = generator ?? throw new ArgumentNullException(nameof(generator));
        _sorter = sorter ?? throw new ArgumentNullException(nameof(sorter));

        GenerateRandomCommand = new RelayCommand(ExecuteGenerate);
        SortByHueCommand = new RelayCommand(ExecuteSort, () => HasPixels);
    }

    private void ExecuteGenerate()
    {
        var models = _generator.Generate(PixelCount);
        LoadPixels(models);
        IsSorted = false;
        HasPixels = true;
        StatusText = $"{PixelCount:N0} pixels generated — colors are random.";
    }

    private void ExecuteSort()
    {
        if (!HasPixels) return;

        var sorted = _sorter.SortByHue(Pixels.Select(p => p.Model));
        LoadPixels(sorted);
        IsSorted = true;
        StatusText = $"{PixelCount:N0} pixels sorted by hue (0° → 360°).";
    }

    private void LoadPixels(IEnumerable<PixelColor> models)
    {
        Pixels.Clear();
        foreach (var m in models)
            Pixels.Add(new PixelViewModel(m));
    }
}
