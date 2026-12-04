using PixelSorter.App.Models;

namespace PixelSorter.App.Services;

/// <summary>
/// Sorts pixels using LINQ OrderBy on the Hue property.
/// </summary>
public class PixelSorterService : IPixelSorterService
{
    /// <inheritdoc />
    public IReadOnlyList<PixelColor> SortByHue(IEnumerable<PixelColor> pixels)
    {
        ArgumentNullException.ThrowIfNull(pixels);
        return pixels.OrderBy(p => p.Hue).ToList();
    }
}
