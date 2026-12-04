using PixelSorter.App.Models;
using PixelSorter.App.Services;
using Xunit;

namespace PixelSorter.Tests;

public class PixelSorterServiceTests
{
    private readonly PixelSorterService _sut = new();

    [Fact]
    public void SortByHue_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _sut.SortByHue(null!));
    }

    [Fact]
    public void SortByHue_EmptyList_ReturnsEmpty()
    {
        var result = _sut.SortByHue(Enumerable.Empty<PixelColor>());
        Assert.Empty(result);
    }

    [Fact]
    public void SortByHue_SinglePixel_ReturnsSingle()
    {
        var pixel = new PixelColor(255, 0, 0);
        var result = _sut.SortByHue(new[] { pixel });
        Assert.Single(result);
    }

    [Fact]
    public void SortByHue_ResultIsAscendingByHue()
    {
        var pixels = new[]
        {
            new PixelColor(0, 0, 255),   // blue  ~240°
            new PixelColor(255, 0, 0),   // red     0°
            new PixelColor(0, 255, 0),   // green ~120°
        };

        var result = _sut.SortByHue(pixels);

        for (int i = 1; i < result.Count; i++)
            Assert.True(result[i].Hue >= result[i - 1].Hue,
                $"Hue at index {i} ({result[i].Hue}) < previous ({result[i-1].Hue})");
    }

    [Fact]
    public void SortByHue_PreservesAllPixels()
    {
        var pixels = new[]
        {
            new PixelColor(255, 0, 0),
            new PixelColor(0, 255, 0),
            new PixelColor(0, 0, 255),
            new PixelColor(128, 128, 0),
        };

        var result = _sut.SortByHue(pixels);
        Assert.Equal(pixels.Length, result.Count);
    }

    [Fact]
    public void SortByHue_RedFirst_GreenSecond_BlueThird()
    {
        var red   = new PixelColor(255, 0, 0);
        var green = new PixelColor(0, 255, 0);
        var blue  = new PixelColor(0, 0, 255);

        var result = _sut.SortByHue(new[] { blue, green, red });

        Assert.Equal(red.Hue,   result[0].Hue, 1);
        Assert.Equal(green.Hue, result[1].Hue, 1);
        Assert.Equal(blue.Hue,  result[2].Hue, 1);
    }

    [Fact]
    public void SortByHue_LargeInput_SortsCorrectly()
    {
        var rng = new Random(99);
        var pixels = Enumerable.Range(0, 10000)
            .Select(_ => new PixelColor((byte)rng.Next(256), (byte)rng.Next(256), (byte)rng.Next(256)))
            .ToList();

        var result = _sut.SortByHue(pixels);

        Assert.Equal(pixels.Count, result.Count);
        for (int i = 1; i < result.Count; i++)
            Assert.True(result[i].Hue >= result[i - 1].Hue);
    }
}
