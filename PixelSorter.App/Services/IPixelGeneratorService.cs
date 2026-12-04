using PixelSorter.App.Models;

namespace PixelSorter.App.Services;

/// <summary>
/// Service responsible for generating random pixels.
/// </summary>
public interface IPixelGeneratorService
{
    /// <summary>
    /// Generates a list of random pixels with random RGB colors.
    /// </summary>
    /// <param name="count">Number of pixels to generate.</param>
    IReadOnlyList<PixelColor> GenerateRandom(int count);
}
