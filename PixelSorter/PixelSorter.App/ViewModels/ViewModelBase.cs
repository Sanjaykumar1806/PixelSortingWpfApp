using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PixelSorter.App.ViewModels;

/// <summary>Base class providing INotifyPropertyChanged for all ViewModels.</summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
