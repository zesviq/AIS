using System.Windows;

namespace AIS.Wpf;

/// <summary>Общий базовый класс всех WPF-представлений.</summary>
public class View : Window
{
    protected View()
    {
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
    }
}
