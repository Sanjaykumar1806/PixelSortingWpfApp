using PixelSorter.App.Models;
using Xunit;

namespace PixelSorter.Tests;

public class PixelColorTests
{
    [Fact]
    public void Constructor_StoresRgbValues()
    {
        var p = new PixelColor(100, 150, 200);
        Assert.Equal(100, p.R);
        Assert.Equal(150, p.G);
        Assert.Equal(200, p.B);
    }

    [Theory]
    [InlineData(255, 0, 0,   0.0)]   // pure red   → 0°
    [InlineData(0, 255, 0,  120.0)]  // pure green → 120°
    [InlineData(0, 0, 255, 240.0)]   // pure blue  → 240°
    public void Hue_PrimaryColors_CorrectDegrees(byte r, byte g, byte b, double expectedHue)
    {
        var p = new PixelColor(r, g, b);
        Assert.Equal(expectedHue, p.Hue, precision: 1);
    }

    [Fact]
    public void Hue_GrayPixel_IsZero()
    {
        var p = new PixelColor(128, 128, 128);
        Assert.Equal(0.0, p.Hue, precision: 5);
    }

    [Fact]
    public void Hue_BlackPixel_IsZero()
    {
        var p = new PixelColor(0, 0, 0);
        Assert.Equal(0.0, p.Hue, precision: 5);
    }

    [Fact]
    public void Hue_WhitePixel_IsZero()
    {
        var p = new PixelColor(255, 255, 255);
        Assert.Equal(0.0, p.Hue, precision: 5);
    }

    [Fact]
    public void Hue_AlwaysInRange()
    {
        var rng = new Random(42);
        for (int i = 0; i < 1000; i++)
        {
            var p = new PixelColor((byte)rng.Next(256), (byte)rng.Next(256), (byte)rng.Next(256));
            Assert.InRange(p.Hue, 0.0, 360.0);
        }
    }

    [Theory]
    [InlineData(255, 0, 0)]
    [InlineData(0, 255, 0)]
    [InlineData(0, 0, 255)]
    public void Saturation_PrimaryColors_IsOne(byte r, byte g, byte b)
    {
        var p = new PixelColor(r, g, b);
        Assert.Equal(1.0, p.Saturation, precision: 5);
    }

    [Fact]
    public void ToString_ContainsRgbValues()
    {
        var p = new PixelColor(10, 20, 30);
        Assert.Contains("10", p.ToString());
        Assert.Contains("20", p.ToString());
        Assert.Contains("30", p.ToString());
    }
}
