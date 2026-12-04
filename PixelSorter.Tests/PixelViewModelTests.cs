using FluentAssertions;
using PixelSorter.App.Models;
using PixelSorter.App.ViewModels;
using Xunit;

namespace PixelSorter.Tests;

public class PixelViewModelTests
{
    [Fact]
    public void Constructor_NullModel_Throws()
    {
        Action act = () => new PixelViewModel(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_ExposesModel()
    {
        var model = new PixelColor(255, 128, 0);
        var vm = new PixelViewModel(model);
        vm.Model.Should().Be(model);
    }

    [Fact]
    public void Constructor_CreatesBrushWithCorrectColor()
    {
        var vm = new PixelViewModel(new PixelColor(200, 100, 50));

        vm.Brush.Color.R.Should().Be(200);
        vm.Brush.Color.G.Should().Be(100);
        vm.Brush.Color.B.Should().Be(50);
    }

    [Fact]
    public void Constructor_BrushIsFrozen()
    {
        var vm = new PixelViewModel(new PixelColor(10, 20, 30));
        vm.Brush.IsFrozen.Should().BeTrue();
    }

    [Fact]
    public void HueInfo_ContainsHueValue()
    {
        var vm = new PixelViewModel(new PixelColor(255, 0, 0)); // ~0°
        vm.HueInfo.Should().StartWith("H:").And.Contain("°");
    }
}
