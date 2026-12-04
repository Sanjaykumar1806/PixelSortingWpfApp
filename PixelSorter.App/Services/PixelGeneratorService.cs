using PixelSorter.App.Models;

namespace PixelSorter.App.Services;

/// <summary>
/// Generates pixels with random RGB colors using a cryptographically-seeded Random.
/// </summary>
public class PixelGeneratorService : IPixelGeneratorService
{
    private readonly Random _random;

    public PixelGeneratorService() : this(new Random()) { }

    public PixelGeneratorService(Random random)
    {
        _random = random;
    }

    /// <inheritdoc />
    public IReadOnlyList<PixelColor> GenerateRandom(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be non-negative.");

        var pixels = new List<PixelColor>(count);
        for (int i = 0; i < count; i++)
        {
            byte r = (byte)_random.Next(0, 256);
            byte g = (byte)_random.Next(0, 256);
            byte b = (byte)_random.Next(0, 256);
            pixels.Add(new PixelColor(r, g, b));
        }
        return pixels;
    }
}
