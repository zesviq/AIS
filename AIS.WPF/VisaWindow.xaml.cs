using AIS.Core;
using System.Windows;

namespace AIS.Wpf;

/// <summary>Диалог создания и редактирования визы.</summary>
public partial class VisaWindow : Window
{
    public Visa? ResultVisa { get; private set; }

    public VisaWindow(Visa? visa = null)
    {
        InitializeComponent();
        TypeBox.ItemsSource = Enum.GetValues<VisaType>();
        StatusBox.ItemsSource = Enum.GetValues<VisaStatus>();
        TypeBox.SelectedItem = visa?.Type ?? VisaType.Tourist;
        StatusBox.SelectedItem = visa?.Status ?? VisaStatus.Active;

        if (visa is null) return;
        CountryBox.Text = visa.Country;
        NumberBox.Text = visa.Number;
        IssuePicker.SelectedDate = visa.IssueDate;
        FromPicker.SelectedDate = visa.ValidFrom == DateTime.MinValue ? null : visa.ValidFrom;
        ToPicker.SelectedDate = visa.ValidTo == DateTime.MinValue ? null : visa.ValidTo;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CountryBox.Text) ||
            string.IsNullOrWhiteSpace(NumberBox.Text) ||
            TypeBox.SelectedItem is not VisaType type ||
            StatusBox.SelectedItem is not VisaStatus status ||
            FromPicker.SelectedDate is not DateTime from ||
            ToPicker.SelectedDate is not DateTime to)
        {
            MessageBox.Show("Заполните страну, номер, тип, статус и даты действия визы.",
                "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (to < from)
        {
            MessageBox.Show("Дата окончания визы не может быть раньше даты начала.",
                "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ResultVisa = new Visa
        {
            Country = CountryBox.Text.Trim().ToUpperInvariant(),
            Number = NumberBox.Text.Trim(),
            Type = type,
            Status = status,
            IssueDate = IssuePicker.SelectedDate,
            ValidFrom = from,
            ValidTo = to
        };
        DialogResult = true;
    }
}
