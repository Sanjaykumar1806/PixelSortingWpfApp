using System.Windows.Media;
using PixelSorter.App.Models;
using PixelSorter.App.ViewModels;
using Xunit;

namespace PixelSorter.Tests;

public class PixelViewModelTests
{
    [Fact]
    public void Constructor_NullModel_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new PixelViewModel(null!));
    }

    [Fact]
    public void Constructor_SetsModelCorrectly()
    {
        var model = new PixelColor(10, 20, 30);
        var vm = new PixelViewModel(model);
        Assert.Same(model, vm.Model);
    }

    [Fact]
    public void Brush_MatchesModelRgb()
    {
        var model = new PixelColor(100, 150, 200);
        var vm = new PixelViewModel(model);

        Assert.Equal(100, vm.Brush.Color.R);
        Assert.Equal(150, vm.Brush.Color.G);
        Assert.Equal(200, vm.Brush.Color.B);
    }

    [Fact]
    public void Brush_IsFrozen()
    {
        var vm = new PixelViewModel(new PixelColor(1, 2, 3));
        Assert.True(vm.Brush.IsFrozen);
    }

    [Fact]
    public void HueInfo_ContainsHueDegrees()
    {
        var model = new PixelColor(255, 0, 0); // red ~0°
        var vm = new PixelViewModel(model);
        Assert.Contains("°", vm.HueInfo);
    }
}
