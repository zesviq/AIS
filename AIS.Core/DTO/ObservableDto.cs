using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AIS.Core.DTO;

/// <summary>
/// Базовый класс DTO, сообщающий WPF об изменении своих свойств.
/// Доменным сущностям INotifyPropertyChanged не требуется.
/// </summary>
public abstract class ObservableDto : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
