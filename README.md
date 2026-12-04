# Pixel Color Sorter

A WPF application that generates random pixels and sorts them by **Hue** value.

---

## Architecture

The solution follows **MVVM (Model-View-ViewModel)** with clean separation of concerns and constructor-based dependency injection.

```
PixelSorter/
├── PixelSorter.App/
│   ├── Models/
│   │   └── PixelColor.cs            # Domain model — RGB + HSL conversion
│   ├── Services/
│   │   ├── IPixelGeneratorService.cs
│   │   ├── IPixelSorterService.cs
│   │   ├── PixelGeneratorService.cs # Generates random pixels
│   │   └── PixelSorterService.cs    # Sorts pixels by Hue (LINQ OrderBy)
│   ├── ViewModels/
│   │   ├── ViewModelBase.cs         # INotifyPropertyChanged base
│   │   ├── RelayCommand.cs          # ICommand implementation
│   │   ├── PixelViewModel.cs        # Wraps PixelColor + exposes SolidColorBrush
│   │   └── MainViewModel.cs         # Drives the UI — commands, state
│   ├── Views/
│   │   ├── MainWindow.xaml          # WPF layout (dark Catppuccin-inspired)
│   │   └── MainWindow.xaml.cs       # Minimal code-behind (only DI wiring)
│   ├── Converters/
│   │   ├── BoolToVisibilityConverter.cs
│   │   └── SortStateToTextConverter.cs
│   └── App.xaml.cs                  # Composition root — manual DI
│
└── PixelSorter.Tests/
    ├── PixelColorTests.cs           # HSL conversion, hue range validation
    ├── PixelGeneratorServiceTests.cs# Count, seeded randomness, performance
    ├── PixelSorterServiceTests.cs   # Sort order, immutability, performance
    ├── MainViewModelTests.cs        # Command logic, state transitions, INPC
    └── PixelViewModelTests.cs       # Brush creation, frozen state
```

---

## Key Design Decisions

| Decision | Rationale |
|---|---|
| **MVVM** | Testable ViewModels with no UI dependencies |
| **Manual DI** (no framework) | Keeps it simple; App.xaml.cs is the composition root |
| **Interfaces for services** | Enables Moq-based unit testing in isolation |
| **`PixelColor` is immutable** | Records hue once on construction; safe for multi-threaded use |
| **`Brush.Freeze()`** | WPF frozen brushes are shared across threads without locks |
| **`IReadOnlyList<T>` returns** | Prevents callers from mutating service outputs |
| **`RelayCommand` (custom)** | Avoids MVVM-Toolkit overhead for a small project |

---

## How to Run

### Prerequisites
- .NET 8 SDK
- Windows (WPF requirement)

### Build & Run
```bash
dotnet build PixelSorter.sln
```

WPF runs on Windows. To create a single-file Windows x64 executable from Windows or macOS, run this from the repository root:

```bash
dotnet publish PixelSorter.App/PixelSorter.App.csproj -p:PublishProfile=win-x64
```

The executable is written to `PixelSorter.App/bin/Release/net8.0-windows/win-x64/publish/PixelSorter.App.exe`. Copy and run that file on a 64-bit Windows machine. This is a portable executable, not an installer; an installer would need a separate packaging step.

### Run Tests
```bash
dotnet test PixelSorter.Tests
```

---

## Color Sorting — Hue Explained

Pixels are sorted by their **Hue** angle in the HSL color wheel:

| Hue | Color |
|-----|-------|
| 0°  | Red |
| 60° | Yellow |
| 120° | Green |
| 180° | Cyan |
| 240° | Blue |
| 300° | Magenta |
| 360° | Red (wraps) |

After sorting, the pixel canvas transitions from a random noise pattern into a smooth rainbow gradient — demonstrating the effectiveness of HSL-based color organization.
