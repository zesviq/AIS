using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AIS.Presenter.ViewModels;

/// <summary>Общий базовый класс ViewModel.</summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<CloseRequestedEventArgs>? CloseRequested;

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected void RequestClose(bool dialogResult) =>
        CloseRequested?.Invoke(this, new CloseRequestedEventArgs(dialogResult));
}

public sealed class CloseRequestedEventArgs(bool dialogResult) : EventArgs
{
    public bool DialogResult { get; } = dialogResult;
}
