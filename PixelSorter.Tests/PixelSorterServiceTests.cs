using FluentAssertions;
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
        Action act = () => _sut.SortByHue(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void SortByHue_EmptyCollection_ReturnsEmpty()
    {
        var result = _sut.SortByHue(Enumerable.Empty<PixelColor>());
        result.Should().BeEmpty();
    }

    [Fact]
    public void SortByHue_SinglePixel_ReturnsSinglePixel()
    {
        var pixel = new PixelColor(255, 0, 0);
        var result = _sut.SortByHue(new[] { pixel });
        result.Should().ContainSingle().Which.Should().Be(pixel);
    }

    [Fact]
    public void SortByHue_ResultIsOrderedByHue()
    {
        // Red(0°), Green(120°), Blue(240°) — deliberately scrambled
        var pixels = new[]
        {
            new PixelColor(0, 0, 255),   // Blue  ~240°
            new PixelColor(255, 0, 0),   // Red   ~0°
            new PixelColor(0, 255, 0),   // Green ~120°
        };

        var sorted = _sut.SortByHue(pixels);

        sorted[0].Hue.Should().BeApproximately(0.0, 0.5);
        sorted[1].Hue.Should().BeApproximately(120.0, 0.5);
        sorted[2].Hue.Should().BeApproximately(240.0, 0.5);
    }

    [Fact]
    public void SortByHue_HueIsNonDecreasing()
    {
        var rng = new Random(7);
        var pixels = Enumerable.Range(0, 500).Select(_ =>
            new PixelColor((byte)rng.Next(256), (byte)rng.Next(256), (byte)rng.Next(256)));

        var sorted = _sut.SortByHue(pixels).ToList();

        for (int i = 1; i < sorted.Count; i++)
            sorted[i].Hue.Should().BeGreaterThanOrEqualTo(sorted[i - 1].Hue,
                because: $"index {i} hue ({sorted[i].Hue:F1}°) should be >= previous ({sorted[i - 1].Hue:F1}°)");
    }

    [Fact]
    public void SortByHue_PreservesAllPixels()
    {
        var pixels = new[]
        {
            new PixelColor(10, 20, 30),
            new PixelColor(40, 50, 60),
            new PixelColor(70, 80, 90),
        };

        var sorted = _sut.SortByHue(pixels);

        sorted.Should().HaveCount(pixels.Length);
        sorted.Should().BeEquivalentTo(pixels);
    }

    [Fact]
    public void SortByHue_DoesNotModifySource()
    {
        var pixels = new[]
        {
            new PixelColor(0, 0, 255),
            new PixelColor(255, 0, 0),
        };
        var originalHues = pixels.Select(p => p.Hue).ToList();

        _sut.SortByHue(pixels);

        pixels.Select(p => p.Hue).Should().BeEquivalentTo(originalHues,
            because: "source collection should remain unchanged");
    }

    [Fact]
    public void SortByHue_AllSameHue_ReturnsSameCount()
    {
        // All pure red
        var pixels = Enumerable.Range(0, 50).Select(_ => new PixelColor(255, 0, 0));
        var sorted = _sut.SortByHue(pixels);
        sorted.Should().HaveCount(50);
    }

    [Fact]
    public void SortByHue_LargeInput_CompletesQuickly()
    {
        var rng = new Random(99);
        var pixels = Enumerable.Range(0, 10_000)
            .Select(_ => new PixelColor((byte)rng.Next(256), (byte)rng.Next(256), (byte)rng.Next(256)))
            .ToList();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        _sut.SortByHue(pixels);
        sw.Stop();

        sw.ElapsedMilliseconds.Should().BeLessThan(200,
            "sorting 10,000 pixels should complete in under 200ms");
    }
}
