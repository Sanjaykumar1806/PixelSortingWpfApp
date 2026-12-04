using System.Collections.ObjectModel;
using System.Windows.Input;
using PixelSorter.App.Services;

namespace PixelSorter.App.ViewModels;

/// <summary>
/// Main ViewModel driving the pixel generator/sorter UI.
/// Follows MVVM: no direct UI references, all state exposed via bindable properties.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private const int PixelCount = 10_000;

    private readonly IPixelGeneratorService _generatorService;
    private readonly IPixelSorterService _sorterService;

    private ObservableCollection<PixelViewModel> _pixels = new();
    private string _statusText = "Press \"Random Colors\" to generate pixels.";
    private bool _hasSorted;
    private bool _hasPixels;

    // ── Properties ─────────────────────────────────────────────────────────────

    public ObservableCollection<PixelViewModel> Pixels
    {
        get => _pixels;
        private set => SetProperty(ref _pixels, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public bool HasPixels
    {
        get => _hasPixels;
        private set => SetProperty(ref _hasPixels, value);
    }

    public bool HasSorted
    {
        get => _hasSorted;
        private set => SetProperty(ref _hasSorted, value);
    }

    public int TotalPixels => PixelCount;

    // ── Commands ────────────────────────────────────────────────────────────────

    public ICommand GenerateRandomCommand { get; }
    public ICommand SortByHueCommand { get; }

    // ── Constructor ─────────────────────────────────────────────────────────────

    public MainViewModel(IPixelGeneratorService generatorService, IPixelSorterService sorterService)
    {
        _generatorService = generatorService ?? throw new ArgumentNullException(nameof(generatorService));
        _sorterService = sorterService ?? throw new ArgumentNullException(nameof(sorterService));

        GenerateRandomCommand = new RelayCommand(ExecuteGenerateRandom);
        SortByHueCommand = new RelayCommand(ExecuteSortByHue, () => HasPixels && !HasSorted);
    }

    // ── Command Handlers ────────────────────────────────────────────────────────

    private void ExecuteGenerateRandom()
    {
        var models = _generatorService.GenerateRandom(PixelCount);
        var viewModels = models.Select(p => new PixelViewModel(p));

        Pixels = new ObservableCollection<PixelViewModel>(viewModels);
        HasPixels = true;
        HasSorted = false;
        StatusText = $"{PixelCount:N0} pixels generated randomly. Press \"Sort by Color\" to sort by Hue.";
    }

    private void ExecuteSortByHue()
    {
        if (!HasPixels) return;

        var sorted = _sorterService.SortByHue(Pixels.Select(p => p.Model));
        var viewModels = sorted.Select(p => new PixelViewModel(p));

        Pixels = new ObservableCollection<PixelViewModel>(viewModels);
        HasSorted = true;
        StatusText = $"{PixelCount:N0} pixels sorted by Hue (0° → 360°).";
    }
}
