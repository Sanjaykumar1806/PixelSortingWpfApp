using PixelSorter.App.Models;

namespace PixelSorter.App.Services;

public interface IPixelSorterService
{
    IReadOnlyList<PixelColor> SortByHue(IEnumerable<PixelColor> pixels);
}
