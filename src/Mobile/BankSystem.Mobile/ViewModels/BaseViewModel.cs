using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BankSystem.Mobile.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _isBusy;
    private string? _error;

    public bool IsBusy { get => _isBusy; set => Set(ref _isBusy, value); }
    public string? Error { get => _error; set => Set(ref _error, value); }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
