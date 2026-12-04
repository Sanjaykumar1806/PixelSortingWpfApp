# Pixel Color Sorter

A WPF application that generates random pixels and sorts them by hue (HSL color space).

## Architecture

```
PixelSorter.sln
├── PixelSorter.App          # WPF application (net8.0-windows)
│   ├── Models/
│   │   └── PixelColor.cs            # Immutable pixel model with HSL computation
│   ├── Services/
│   │   ├── IPixelGeneratorService.cs
│   │   ├── PixelGeneratorService.cs # Generates random RGB pixels
│   │   ├── IPixelSorterService.cs
│   │   └── PixelSorterService.cs    # Sorts pixels by hue (ascending)
│   ├── ViewModels/
│   │   ├── ViewModelBase.cs         # INotifyPropertyChanged base
│   │   ├── PixelViewModel.cs        # Wraps PixelColor, exposes frozen Brush
│   │   └── MainViewModel.cs         # Main orchestrator ViewModel
│   ├── Commands/
│   │   └── RelayCommand.cs          # ICommand delegate implementation
│   ├── Converters/
│   │   ├── BoolToVisibilityConverter.cs
│   │   └── ZeroToVisibilityConverter.cs
│   ├── Views/
│   │   ├── MainWindow.xaml          # 100×100 UniformGrid pixel canvas
│   │   └── MainWindow.xaml.cs
│   ├── App.xaml
│   └── App.xaml.cs                  # Composition root (manual DI)
│
└── PixelSorter.Tests        # xUnit test project (net8.0-windows)
    ├── PixelColorTests.cs
    ├── PixelGeneratorServiceTests.cs
    ├── PixelSorterServiceTests.cs
    ├── PixelViewModelTests.cs
    └── MainViewModelTests.cs
```

## Design Patterns

| Pattern | Where |
|---------|-------|
| **MVVM** | ViewModels are fully decoupled from Views |
| **Dependency Injection** | Services injected via constructor; composition root in `App.xaml.cs` |
| **Command** | `RelayCommand` wraps execute/canExecute delegates |
| **Repository / Service** | `IPixelGeneratorService`, `IPixelSorterService` |
| **Converter** | `BoolToVisibilityConverter`, `ZeroToVisibilityConverter` |

## Requirements

- .NET 8 SDK
- Windows (WPF)

## Build & Run

```bash
dotnet build PixelSorter.sln
dotnet run --project PixelSorter.App/PixelSorter.App.csproj
```

## Run Tests

```bash
dotnet test PixelSorter.Tests/PixelSorter.Tests.csproj
```

## How it works

1. **Random Colors** — `PixelGeneratorService` creates 10,000 pixels (100×100) with random R, G, B values (0–255).
2. **Sort by Hue** — `PixelSorterService` orders all pixels by their HSL hue angle (0°–360°), producing a smooth rainbow gradient across the canvas.
3. The UI uses a `UniformGrid` with 100 rows × 100 columns. Each cell is a `Rectangle` bound to a frozen `SolidColorBrush`.
