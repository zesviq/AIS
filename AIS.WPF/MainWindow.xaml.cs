using AIS.Core;
using AIS.Core.DTO;
using AIS.Shared;
using System.Collections.ObjectModel;
using System.Windows;

namespace AIS.Wpf;

/// <summary>WPF-представление. Содержит только отображение и генерацию событий.</summary>
public partial class MainWindow : Window, IView
{
    public ObservableCollection<PassportDto> Passports { get; } = new();
    public int? SelectedPassportId => (PassportsGrid.SelectedItem as PassportDto)?.Id;

    public event EventHandler? CreatePassportRequested;
    public event EventHandler? EditPassportRequested;
    public event EventHandler? DeletePassportRequested;
    public event EventHandler? ImportMrzRequested;
    public event EventHandler? GroupPassportsRequested;
    public event EventHandler? RefreshRequested;

    private EventHandler? _viewLoaded;
    event EventHandler? IView.Loaded
    {
        add { _viewLoaded += value; Loaded += Window_Loaded; }
        remove { _viewLoaded -= value; Loaded -= Window_Loaded; }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e) =>
        _viewLoaded?.Invoke(this, EventArgs.Empty);

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
    }

    public void DisplayPassports(IReadOnlyList<PassportDto> passports)
    {
        Passports.Clear();
        foreach (var passport in passports)
            Passports.Add(passport);

        StatusText.Text = $"Всего паспортов: {Passports.Count}";
    }

    public PassportEditorResult? ShowPassportEditor(
        PassportDto? passport, IReadOnlyList<VisaDto> visas)
    {
        var domainPassport = passport is null ? null : ApplicationModel.ToEntity(passport);
        var domainVisas = visas.Select(ApplicationModel.ToEntity).ToList();
        var editor = new PassportWindow(domainPassport, domainVisas) { Owner = this };

        if (editor.ShowDialog() != true || editor.ResultPassport is null)
            return null;

        return new PassportEditorResult
        {
            Passport = ApplicationModel.ToDto(editor.ResultPassport),
            Visas = editor.ResultVisas.Select(ApplicationModel.ToDto).ToList()
        };
    }

    public (string FirstLine, string SecondLine)? ShowMrzDialog()
    {
        var dialog = new MRZDialog { Owner = this };
        return dialog.ShowDialog() == true
            ? (dialog.MrzLine1, dialog.MrzLine2)
            : null;
    }

    public bool ConfirmPassportDeletion(PassportDto passport) =>
        MessageBox.Show($"Удалить паспорт № {passport.PassportNumber}?",
            "Подтверждение удаления", MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;

    public void DisplayGroups(IReadOnlyDictionary<string, IReadOnlyList<PassportDto>> groups)
    {
        var passports = groups.Values.SelectMany(items => items)
            .Select(ApplicationModel.ToEntity).ToList();
        new GroupingWindow(passports) { Owner = this }.ShowDialog();
    }

    public void ShowMessage(string message, string title, bool isError = false) =>
        MessageBox.Show(message, title, MessageBoxButton.OK,
            isError ? MessageBoxImage.Error : MessageBoxImage.Information);

    private void Create_Click(object sender, RoutedEventArgs e) =>
        CreatePassportRequested?.Invoke(this, EventArgs.Empty);

    private void Edit_Click(object sender, RoutedEventArgs e) =>
        EditPassportRequested?.Invoke(this, EventArgs.Empty);

    private void Delete_Click(object sender, RoutedEventArgs e) =>
        DeletePassportRequested?.Invoke(this, EventArgs.Empty);

    private void ImportMrz_Click(object sender, RoutedEventArgs e) =>
        ImportMrzRequested?.Invoke(this, EventArgs.Empty);

    private void Group_Click(object sender, RoutedEventArgs e) =>
        GroupPassportsRequested?.Invoke(this, EventArgs.Empty);

    private void Refresh_Click(object sender, RoutedEventArgs e) =>
        RefreshRequested?.Invoke(this, EventArgs.Empty);
}
