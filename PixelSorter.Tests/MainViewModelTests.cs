using FluentAssertions;
using Moq;
using PixelSorter.App.Models;
using PixelSorter.App.Services;
using PixelSorter.App.ViewModels;
using Xunit;

namespace PixelSorter.Tests;

public class MainViewModelTests
{
    private readonly Mock<IPixelGeneratorService> _generatorMock = new();
    private readonly Mock<IPixelSorterService> _sorterMock = new();

    private MainViewModel CreateSut() =>
        new(_generatorMock.Object, _sorterMock.Object);

    private static IReadOnlyList<PixelColor> MakeFakePixels(int count = 5)
        => Enumerable.Range(0, count)
            .Select(i => new PixelColor((byte)(i * 40), (byte)(i * 20), (byte)(i * 10)))
            .ToList();

    // ── Constructor ────────────────────────────────────────────────────────────

    [Fact]
    public void Constructor_NullGenerator_Throws()
    {
        Action act = () => new MainViewModel(null!, _sorterMock.Object);
        act.Should().Throw<ArgumentNullException>().WithParameterName("generatorService");
    }

    [Fact]
    public void Constructor_NullSorter_Throws()
    {
        Action act = () => new MainViewModel(_generatorMock.Object, null!);
        act.Should().Throw<ArgumentNullException>().WithParameterName("sorterService");
    }

    [Fact]
    public void Constructor_DefaultState_HasNoPixels()
    {
        var vm = CreateSut();
        vm.HasPixels.Should().BeFalse();
        vm.HasSorted.Should().BeFalse();
        vm.Pixels.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_TotalPixels_Is10000()
    {
        var vm = CreateSut();
        vm.TotalPixels.Should().Be(10_000);
    }

    // ── GenerateRandomCommand ──────────────────────────────────────────────────

    [Fact]
    public void GenerateRandomCommand_CanAlwaysExecute()
    {
        var vm = CreateSut();
        vm.GenerateRandomCommand.CanExecute(null).Should().BeTrue();
    }

    [Fact]
    public void GenerateRandomCommand_CallsGeneratorService()
    {
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(MakeFakePixels());
        var vm = CreateSut();

        vm.GenerateRandomCommand.Execute(null);

        _generatorMock.Verify(g => g.GenerateRandom(10_000), Times.Once);
    }

    [Fact]
    public void GenerateRandomCommand_SetsHasPixelsTrue()
    {
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(MakeFakePixels());
        var vm = CreateSut();

        vm.GenerateRandomCommand.Execute(null);

        vm.HasPixels.Should().BeTrue();
    }

    [Fact]
    public void GenerateRandomCommand_ResetsHasSortedToFalse()
    {
        var pixels = MakeFakePixels();
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(pixels);
        _sorterMock.Setup(s => s.SortByHue(It.IsAny<IEnumerable<PixelColor>>())).Returns(pixels);
        var vm = CreateSut();

        vm.GenerateRandomCommand.Execute(null);
        vm.SortByHueCommand.Execute(null);
        vm.GenerateRandomCommand.Execute(null); // Re-generate

        vm.HasSorted.Should().BeFalse();
    }

    [Fact]
    public void GenerateRandomCommand_PopulatesPixels()
    {
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(MakeFakePixels(5));
        var vm = CreateSut();

        vm.GenerateRandomCommand.Execute(null);

        vm.Pixels.Should().HaveCount(5);
    }

    [Fact]
    public void GenerateRandomCommand_UpdatesStatusText()
    {
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(MakeFakePixels());
        var vm = CreateSut();

        vm.GenerateRandomCommand.Execute(null);

        vm.StatusText.Should().NotBeNullOrWhiteSpace();
        vm.StatusText.Should().Contain("generated");
    }

    // ── SortByHueCommand ───────────────────────────────────────────────────────

    [Fact]
    public void SortByHueCommand_WithoutPixels_CannotExecute()
    {
        var vm = CreateSut();
        vm.SortByHueCommand.CanExecute(null).Should().BeFalse();
    }

    [Fact]
    public void SortByHueCommand_AfterGenerate_CanExecute()
    {
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(MakeFakePixels());
        var vm = CreateSut();
        vm.GenerateRandomCommand.Execute(null);

        vm.SortByHueCommand.CanExecute(null).Should().BeTrue();
    }

    [Fact]
    public void SortByHueCommand_AfterSort_CannotExecuteAgain()
    {
        var pixels = MakeFakePixels();
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(pixels);
        _sorterMock.Setup(s => s.SortByHue(It.IsAny<IEnumerable<PixelColor>>())).Returns(pixels);
        var vm = CreateSut();
        vm.GenerateRandomCommand.Execute(null);

        vm.SortByHueCommand.Execute(null);

        vm.SortByHueCommand.CanExecute(null).Should().BeFalse();
    }

    [Fact]
    public void SortByHueCommand_CallsSorterService()
    {
        var pixels = MakeFakePixels();
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(pixels);
        _sorterMock.Setup(s => s.SortByHue(It.IsAny<IEnumerable<PixelColor>>())).Returns(pixels);
        var vm = CreateSut();
        vm.GenerateRandomCommand.Execute(null);

        vm.SortByHueCommand.Execute(null);

        _sorterMock.Verify(s => s.SortByHue(It.IsAny<IEnumerable<PixelColor>>()), Times.Once);
    }

    [Fact]
    public void SortByHueCommand_SetsHasSortedTrue()
    {
        var pixels = MakeFakePixels();
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(pixels);
        _sorterMock.Setup(s => s.SortByHue(It.IsAny<IEnumerable<PixelColor>>())).Returns(pixels);
        var vm = CreateSut();
        vm.GenerateRandomCommand.Execute(null);

        vm.SortByHueCommand.Execute(null);

        vm.HasSorted.Should().BeTrue();
    }

    [Fact]
    public void SortByHueCommand_UpdatesStatusText()
    {
        var pixels = MakeFakePixels();
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(pixels);
        _sorterMock.Setup(s => s.SortByHue(It.IsAny<IEnumerable<PixelColor>>())).Returns(pixels);
        var vm = CreateSut();
        vm.GenerateRandomCommand.Execute(null);

        vm.SortByHueCommand.Execute(null);

        vm.StatusText.Should().Contain("sorted");
    }

    // ── INotifyPropertyChanged ─────────────────────────────────────────────────

    [Fact]
    public void GenerateRandomCommand_RaisesPropertyChangedForPixels()
    {
        _generatorMock.Setup(g => g.GenerateRandom(It.IsAny<int>())).Returns(MakeFakePixels());
        var vm = CreateSut();
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        vm.GenerateRandomCommand.Execute(null);

        raised.Should().Contain(nameof(vm.Pixels));
        raised.Should().Contain(nameof(vm.HasPixels));
        raised.Should().Contain(nameof(vm.StatusText));
    }
}
