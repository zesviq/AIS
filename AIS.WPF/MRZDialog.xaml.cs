using System.Windows;

namespace AIS.Wpf;

/// <summary>
/// Диалоговое окно для ввода двух строк машиночитаемой зоны паспорта
/// формата TD3. Выполняет предварительную проверку длины строк;
/// проверка контрольных цифр и разбор выполняются классом AIS.Core.MrzParser.
/// </summary>
public partial class MRZDialog : Window
{
    /// <summary>
    /// Первая строка MRZ, передаваемая главному окну после подтверждения.
    /// </summary>
    public string MrzLine1 { get; private set; } = "";

    /// <summary>
    /// Вторая строка MRZ, передаваемая главному окну после подтверждения.
    /// </summary>
    public string MrzLine2 { get; private set; } = "";

    /// <summary>
    /// Инициализирует элементы диалогового окна.
    /// </summary>
    public MRZDialog()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Проверяет, что обе введённые строки содержат ровно 44 символа,
    /// сохраняет их в свойствах диалога и закрывает окно с положительным результатом.
    /// </summary>
    private void Parse_Click(object sender, RoutedEventArgs e)
    {
        var first = Line1Box.Text.Trim().ToUpperInvariant();
        var second = Line2Box.Text.Trim().ToUpperInvariant();

        if (first.Length != 44 || second.Length != 44)
        {
            MessageBox.Show("Обе строки MRZ должны содержать ровно 44 символа.",
                "Неверная длина", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        MrzLine1 = first;
        MrzLine2 = second;
        DialogResult = true;
    }
}
