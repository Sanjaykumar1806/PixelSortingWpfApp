using PixelSorter.App.Models;
using PixelSorter.App.Services;
using PixelSorter.App.ViewModels;
using Xunit;

namespace PixelSorter.Tests;

// ── Fakes ──────────────────────────────────────────────────────────────────

public class FakeGeneratorService : IPixelGeneratorService
{
    public int CallCount { get; private set; }
    public int LastRequestedCount { get; private set; }

    private readonly IReadOnlyList<PixelColor> _pixels;

    public FakeGeneratorService(int count = 100)
    {
        var rng = new Random(1);
        _pixels = Enumerable.Range(0, count)
            .Select(_ => new PixelColor((byte)rng.Next(256), (byte)rng.Next(256), (byte)rng.Next(256)))
            .ToList();
    }

    public IReadOnlyList<PixelColor> Generate(int count)
    {
        CallCount++;
        LastRequestedCount = count;
        return _pixels;
    }
}

public class FakeSorterService : IPixelSorterService
{
    public int CallCount { get; private set; }

    public IReadOnlyList<PixelColor> SortByHue(IEnumerable<PixelColor> pixels)
    {
        CallCount++;
        return pixels.OrderBy(p => p.Hue).ToList();
    }
}

// ── Tests ──────────────────────────────────────────────────────────────────

public class MainViewModelTests
{
    private readonly FakeGeneratorService _fakeGenerator;
    private readonly FakeSorterService _fakeSorter;
    private readonly MainViewModel _sut;

    public MainViewModelTests()
    {
        _fakeGenerator = new FakeGeneratorService(MainViewModel.PixelCount);
        _fakeSorter = new FakeSorterService();
        _sut = new MainViewModel(_fakeGenerator, _fakeSorter);
    }

    [Fact]
    public void Constructor_NullGenerator_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new MainViewModel(null!, new FakeSorterService()));
    }

    [Fact]
    public void Constructor_NullSorter_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new MainViewModel(new FakeGeneratorService(), null!));
    }

    [Fact]
    public void InitialState_PixelsIsEmpty()
    {
        Assert.Empty(_sut.Pixels);
    }

    [Fact]
    public void InitialState_HasPixelsIsFalse()
    {
        Assert.False(_sut.HasPixels);
    }

    [Fact]
    public void InitialState_IsSortedIsFalse()
    {
        Assert.False(_sut.IsSorted);
    }

    [Fact]
    public void GenerateRandomCommand_PopulatesPixels()
    {
        _sut.GenerateRandomCommand.Execute(null);
        Assert.NotEmpty(_sut.Pixels);
    }

    [Fact]
    public void GenerateRandomCommand_SetsHasPixelsTrue()
    {
        _sut.GenerateRandomCommand.Execute(null);
        Assert.True(_sut.HasPixels);
    }

    [Fact]
    public void GenerateRandomCommand_ResetsSortedFlag()
    {
        _sut.GenerateRandomCommand.Execute(null);
        _sut.SortByHueCommand.Execute(null);
        Assert.True(_sut.IsSorted);

        _sut.GenerateRandomCommand.Execute(null);
        Assert.False(_sut.IsSorted);
    }

    [Fact]
    public void GenerateRandomCommand_UpdatesStatusText()
    {
        var initial = _sut.StatusText;
        _sut.GenerateRandomCommand.Execute(null);
        Assert.NotEqual(initial, _sut.StatusText);
    }

    [Fact]
    public void GenerateRandomCommand_CallsGeneratorOnce()
    {
        _sut.GenerateRandomCommand.Execute(null);
        Assert.Equal(1, _fakeGenerator.CallCount);
    }

    [Fact]
    public void SortByHueCommand_WithNoPixels_DoesNotCallSorter()
    {
        _sut.SortByHueCommand.Execute(null);
        Assert.Equal(0, _fakeSorter.CallCount);
    }

    [Fact]
    public void SortByHueCommand_AfterGenerate_CallsSorter()
    {
        _sut.GenerateRandomCommand.Execute(null);
        _sut.SortByHueCommand.Execute(null);
        Assert.Equal(1, _fakeSorter.CallCount);
    }

    [Fact]
    public void SortByHueCommand_SetsIsSortedTrue()
    {
        _sut.GenerateRandomCommand.Execute(null);
        _sut.SortByHueCommand.Execute(null);
        Assert.True(_sut.IsSorted);
    }

    [Fact]
    public void SortByHueCommand_UpdatesStatusText()
    {
        _sut.GenerateRandomCommand.Execute(null);
        var afterGenerate = _sut.StatusText;
        _sut.SortByHueCommand.Execute(null);
        Assert.NotEqual(afterGenerate, _sut.StatusText);
    }

    [Fact]
    public void SortByHueCommand_PixelsAreSortedByHue()
    {
        _sut.GenerateRandomCommand.Execute(null);
        _sut.SortByHueCommand.Execute(null);

        var hues = _sut.Pixels.Select(p => p.Model.Hue).ToList();
        for (int i = 1; i < hues.Count; i++)
            Assert.True(hues[i] >= hues[i - 1],
                $"Pixel {i} hue {hues[i]:F2} < previous {hues[i-1]:F2}");
    }

    [Fact]
    public void PropertyChanged_FiresWhenStatusTextChanges()
    {
        var fired = new List<string?>();
        _sut.PropertyChanged += (_, e) => fired.Add(e.PropertyName);

        _sut.GenerateRandomCommand.Execute(null);

        Assert.Contains(nameof(MainViewModel.StatusText), fired);
    }

    [Fact]
    public void PropertyChanged_FiresForHasPixels()
    {
        var fired = new List<string?>();
        _sut.PropertyChanged += (_, e) => fired.Add(e.PropertyName);

        _sut.GenerateRandomCommand.Execute(null);

        Assert.Contains(nameof(MainViewModel.HasPixels), fired);
    }
}
