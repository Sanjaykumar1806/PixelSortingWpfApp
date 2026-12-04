using PixelSorter.App.Models;

namespace PixelSorter.App.Services;

/// <summary>
/// Service responsible for sorting pixels by color attributes.
/// </summary>
public interface IPixelSorterService
{
    /// <summary>
    /// Sorts pixels by their Hue value in ascending order.
    /// </summary>
    IReadOnlyList<PixelColor> SortByHue(IEnumerable<PixelColor> pixels);
}
