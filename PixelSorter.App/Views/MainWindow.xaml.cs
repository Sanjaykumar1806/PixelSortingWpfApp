using System.Windows;
using PixelSorter.App.ViewModels;

namespace PixelSorter.App.Views;

/// <summary>
/// Minimal code-behind for MainWindow. All logic is in MainViewModel.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
