using FluentAssertions;
using PixelSorter.App.Models;
using Xunit;

namespace PixelSorter.Tests;

public class PixelColorTests
{
    [Fact]
    public void Constructor_StoresRgbValues()
    {
        var pixel = new PixelColor(255, 128, 64);

        pixel.R.Should().Be(255);
        pixel.G.Should().Be(128);
        pixel.B.Should().Be(64);
    }

    [Fact]
    public void Constructor_PureRed_HasHue0()
    {
        var pixel = new PixelColor(255, 0, 0);
        pixel.Hue.Should().BeApproximately(0.0, 0.1);
    }

    [Fact]
    public void Constructor_PureGreen_HasHue120()
    {
        var pixel = new PixelColor(0, 255, 0);
        pixel.Hue.Should().BeApproximately(120.0, 0.1);
    }

    [Fact]
    public void Constructor_PureBlue_HasHue240()
    {
        var pixel = new PixelColor(0, 0, 255);
        pixel.Hue.Should().BeApproximately(240.0, 0.1);
    }

    [Fact]
    public void Constructor_PureWhite_HasZeroSaturation()
    {
        var pixel = new PixelColor(255, 255, 255);
        pixel.Saturation.Should().BeApproximately(0.0, 0.001);
    }

    [Fact]
    public void Constructor_PureBlack_HasZeroSaturation()
    {
        var pixel = new PixelColor(0, 0, 0);
        pixel.Saturation.Should().BeApproximately(0.0, 0.001);
    }

    [Fact]
    public void Constructor_PureWhite_HasMaxLightness()
    {
        var pixel = new PixelColor(255, 255, 255);
        pixel.Lightness.Should().BeApproximately(1.0, 0.001);
    }

    [Fact]
    public void Constructor_PureBlack_HasZeroLightness()
    {
        var pixel = new PixelColor(0, 0, 0);
        pixel.Lightness.Should().BeApproximately(0.0, 0.001);
    }

    [Theory]
    [InlineData(255, 255, 0, 60.0)]   // Yellow
    [InlineData(0, 255, 255, 180.0)]  // Cyan
    [InlineData(255, 0, 255, 300.0)]  // Magenta
    public void Constructor_KnownColors_CorrectHue(byte r, byte g, byte b, double expectedHue)
    {
        var pixel = new PixelColor(r, g, b);
        pixel.Hue.Should().BeApproximately(expectedHue, 0.5);
    }

    [Fact]
    public void Hue_IsAlwaysInRange0To360()
    {
        var rng = new Random(42);
        for (int i = 0; i < 1000; i++)
        {
            byte r = (byte)rng.Next(256);
            byte g = (byte)rng.Next(256);
            byte b = (byte)rng.Next(256);
            var pixel = new PixelColor(r, g, b);
            pixel.Hue.Should().BeGreaterThanOrEqualTo(0).And.BeLessThan(360);
        }
    }

    [Fact]
    public void ToString_ContainsRgbAndHue()
    {
        var pixel = new PixelColor(255, 0, 0);
        var str = pixel.ToString();
        str.Should().Contain("255").And.Contain("H=");
    }
}
