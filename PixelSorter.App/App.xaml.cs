using System.Windows;
using PixelSorter.App.Services;
using PixelSorter.App.ViewModels;
using PixelSorter.App.Views;

namespace PixelSorter.App;

/// <summary>
/// Application entry point. Performs manual dependency injection (composition root).
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Composition Root — wire up services manually
        IPixelGeneratorService generatorService = new PixelGeneratorService();
        IPixelSorterService sorterService = new PixelSorterService();
        var mainViewModel = new MainViewModel(generatorService, sorterService);

        var mainWindow = new MainWindow(mainViewModel);
        mainWindow.Show();
    }
}
