using PixelSorter.App.Models;

namespace PixelSorter.App.Services;

/// <summary>Sorts pixels by ascending hue value.</summary>
public class PixelSorterService : IPixelSorterService
{
    public IReadOnlyList<PixelColor> SortByHue(IEnumerable<PixelColor> pixels)
    {
        if (pixels is null) throw new ArgumentNullException(nameof(pixels));
        return pixels.OrderBy(p => p.Hue).ToList();
    }
}
