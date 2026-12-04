using FluentAssertions;
using PixelSorter.App.Services;
using Xunit;

namespace PixelSorter.Tests;

public class PixelGeneratorServiceTests
{
    private readonly PixelGeneratorService _sut = new();

    [Fact]
    public void GenerateRandom_ReturnsRequestedCount()
    {
        var result = _sut.GenerateRandom(500);
        result.Should().HaveCount(500);
    }

    [Fact]
    public void GenerateRandom_ZeroCount_ReturnsEmptyList()
    {
        var result = _sut.GenerateRandom(0);
        result.Should().BeEmpty();
    }

    [Fact]
    public void GenerateRandom_NegativeCount_ThrowsArgumentOutOfRange()
    {
        Action act = () => _sut.GenerateRandom(-1);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void GenerateRandom_PixelsAreNotNull()
    {
        var result = _sut.GenerateRandom(100);
        result.Should().AllSatisfy(p => p.Should().NotBeNull());
    }

    [Fact]
    public void GenerateRandom_ProducesVariedColors()
    {
        // With 1000 pixels, the chance all are identical is astronomically small
        var result = _sut.GenerateRandom(1000);
        var distinctHues = result.Select(p => (int)p.Hue).Distinct().Count();
        distinctHues.Should().BeGreaterThan(10);
    }

    [Fact]
    public void GenerateRandom_DifferentSeeds_ProduceDifferentResults()
    {
        var sut1 = new PixelGeneratorService(new Random(1));
        var sut2 = new PixelGeneratorService(new Random(2));

        var result1 = sut1.GenerateRandom(10).Select(p => p.R).ToList();
        var result2 = sut2.GenerateRandom(10).Select(p => p.R).ToList();

        result1.Should().NotBeEquivalentTo(result2);
    }

    [Fact]
    public void GenerateRandom_SameSeed_ProducesSameResults()
    {
        var sut1 = new PixelGeneratorService(new Random(42));
        var sut2 = new PixelGeneratorService(new Random(42));

        var result1 = sut1.GenerateRandom(10).Select(p => p.R).ToList();
        var result2 = sut2.GenerateRandom(10).Select(p => p.R).ToList();

        result1.Should().BeEquivalentTo(result2);
    }

    [Fact]
    public void GenerateRandom_LargeCount_CompletesQuickly()
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        _sut.GenerateRandom(10_000);
        sw.Stop();

        sw.ElapsedMilliseconds.Should().BeLessThan(500,
            "generating 10,000 pixels should complete in under 500ms");
    }
}
