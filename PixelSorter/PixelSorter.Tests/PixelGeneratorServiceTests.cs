using PixelSorter.App.Services;
using Xunit;

namespace PixelSorter.Tests;

public class PixelGeneratorServiceTests
{
    private readonly PixelGeneratorService _sut = new(new Random(0));

    [Fact]
    public void Generate_ReturnsExactCount()
    {
        var result = _sut.Generate(500);
        Assert.Equal(500, result.Count);
    }

    [Fact]
    public void Generate_ZeroCount_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.Generate(0));
    }

    [Fact]
    public void Generate_NegativeCount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.Generate(-1));
    }

    [Fact]
    public void Generate_NoNullPixels()
    {
        var result = _sut.Generate(100);
        Assert.All(result, p => Assert.NotNull(p));
    }

    [Fact]
    public void Generate_ProducesVariedColors()
    {
        // With 1000 pixels it would be astronomically unlikely to get all the same color
        var result = _sut.Generate(1000);
        var distinctHues = result.Select(p => p.Hue).Distinct().Count();
        Assert.True(distinctHues > 10, "Expected many distinct hue values");
    }

    [Fact]
    public void Generate_AllRgbInValidRange()
    {
        var result = _sut.Generate(200);
        Assert.All(result, p =>
        {
            Assert.InRange(p.R, byte.MinValue, byte.MaxValue);
            Assert.InRange(p.G, byte.MinValue, byte.MaxValue);
            Assert.InRange(p.B, byte.MinValue, byte.MaxValue);
        });
    }
}
