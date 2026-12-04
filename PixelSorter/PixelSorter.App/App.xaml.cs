using System.Windows;
using PixelSorter.App.Services;
using PixelSorter.App.ViewModels;
using PixelSorter.App.Views;

namespace PixelSorter.App;

/// <summary>
/// Application entry point — composition root for manual dependency injection.
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        IPixelGeneratorService generatorService = new PixelGeneratorService();
        IPixelSorterService sorterService = new PixelSorterService();
        var viewModel = new MainViewModel(generatorService, sorterService);

        var mainWindow = new MainWindow(viewModel);
        mainWindow.Show();
    }
}
