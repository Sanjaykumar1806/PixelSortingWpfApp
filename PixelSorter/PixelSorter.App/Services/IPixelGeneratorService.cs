using PixelSorter.App.Models;

namespace PixelSorter.App.Services;

public interface IPixelGeneratorService
{
    IReadOnlyList<PixelColor> Generate(int count);
}
