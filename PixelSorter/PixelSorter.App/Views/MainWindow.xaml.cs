using System.Windows;
using PixelSorter.App.ViewModels;

namespace PixelSorter.App.Views;

/// <summary>
/// Code-behind for MainWindow. No business logic — only wires ViewModel to DataContext.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
    }
}
