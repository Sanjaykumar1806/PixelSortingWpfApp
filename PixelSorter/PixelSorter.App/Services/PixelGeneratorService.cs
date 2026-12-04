using PixelSorter.App.Models;

namespace PixelSorter.App.Services;

/// <summary>Generates pixels with random RGB colors.</summary>
public class PixelGeneratorService : IPixelGeneratorService
{
    private readonly Random _random;

    public PixelGeneratorService(Random? random = null)
    {
        _random = random ?? new Random();
    }

    public IReadOnlyList<PixelColor> Generate(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be positive.");

        var pixels = new PixelColor[count];
        for (int i = 0; i < count; i++)
            pixels[i] = new PixelColor(
                (byte)_random.Next(256),
                (byte)_random.Next(256),
                (byte)_random.Next(256));
        return pixels;
    }
}
