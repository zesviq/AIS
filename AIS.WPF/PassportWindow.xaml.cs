using AIS.Core;
using System.Collections.ObjectModel;
using System.Windows;

namespace AIS.Wpf;

/// <summary>
/// Окно создания и редактирования паспорта и связанных с ним виз.
/// </summary>
public partial class PassportWindow : Window
{
    public Passport? ResultPassport { get; private set; }
    public IReadOnlyList<Visa> ResultVisas { get; private set; } = [];

    private readonly ObservableCollection<Visa> _visas = new();

    public PassportWindow(Passport? passport = null, IEnumerable<Visa>? visas = null)
    {
        InitializeComponent();
        TypeBox.ItemsSource = Enum.GetValues<DocumentTypes.DocumentType>();
        TypeBox.SelectedItem = passport?.Type ?? DocumentTypes.DocumentType.NationalPassport;
        VisasGrid.ItemsSource = _visas;

        if (visas is not null)
            foreach (var visa in visas)
                _visas.Add(CopyVisa(visa));

        if (passport is null) return;

        AuthorityBox.Text = passport.IssuingAuthority ?? "";
        SurnameBox.Text = passport.Surname;
        GivenNamesBox.Text = passport.GivenNames;
        NumberBox.Text = passport.PassportNumber;
        NationalityBox.Text = passport.Nationality;
        SexBox.Text = passport.Sex ?? "";
        BirthPicker.SelectedDate = ValidDate(passport.DateOfBirth);
        IssuePicker.SelectedDate = ValidDate(passport.DateOfIssue);
        ExpiryPicker.SelectedDate = ValidDate(passport.ExpiryDate);
        PersonalNumberBox.Text = passport.PersonalNumber ?? "";
        PlaceOfBirthBox.Text = passport.PlaceOfBirth ?? "";
    }

    private static Visa CopyVisa(Visa visa) => new()
    {
        Id = visa.Id,
        PassportId = visa.PassportId,
        Country = visa.Country,
        Type = visa.Type,
        Number = visa.Number,
        IssueDate = visa.IssueDate,
        ValidFrom = visa.ValidFrom,
        ValidTo = visa.ValidTo,
        Status = visa.Status
    };

    private static DateTime? ValidDate(DateTime value) =>
        value == DateTime.MinValue ? null : value;

    private void AddVisa_Click(object sender, RoutedEventArgs e)
    {
        var editor = new VisaWindow { Owner = this };
        if (editor.ShowDialog() == true && editor.ResultVisa is not null)
            _visas.Add(editor.ResultVisa);
    }

    private void EditVisa_Click(object sender, RoutedEventArgs e)
    {
        if (VisasGrid.SelectedItem is not Visa selected)
        {
            MessageBox.Show("Выберите визу для изменения.", "Нет выбора",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var editor = new VisaWindow(CopyVisa(selected)) { Owner = this };
        if (editor.ShowDialog() == true && editor.ResultVisa is not null)
        {
            var updated = editor.ResultVisa;
            updated.Id = selected.Id;
            updated.PassportId = selected.PassportId;
            var index = _visas.IndexOf(selected);
            _visas[index] = updated;
            VisasGrid.SelectedItem = updated;
        }
    }

    private void DeleteVisa_Click(object sender, RoutedEventArgs e)
    {
        if (VisasGrid.SelectedItem is not Visa selected)
        {
            MessageBox.Show("Выберите визу для удаления.", "Нет выбора",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show($"Удалить визу № {selected.Number}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            _visas.Remove(selected);
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SurnameBox.Text) ||
            string.IsNullOrWhiteSpace(GivenNamesBox.Text) ||
            string.IsNullOrWhiteSpace(NumberBox.Text) ||
            string.IsNullOrWhiteSpace(NationalityBox.Text))
        {
            MessageBox.Show("Заполните фамилию, имя, номер паспорта и гражданство.",
                "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (TypeBox.SelectedItem is not DocumentTypes.DocumentType documentType)
        {
            MessageBox.Show("Выберите тип документа.");
            return;
        }

        ResultPassport = new Passport
        {
            Type = documentType,
            IssuingAuthority = EmptyToNull(AuthorityBox.Text),
            Surname = SurnameBox.Text.Trim(),
            GivenNames = GivenNamesBox.Text.Trim(),
            PassportNumber = NumberBox.Text.Trim(),
            Nationality = NationalityBox.Text.Trim().ToUpperInvariant(),
            Sex = EmptyToNull(SexBox.Text.Trim().ToUpperInvariant()),
            DateOfBirth = BirthPicker.SelectedDate ?? DateTime.MinValue,
            DateOfIssue = IssuePicker.SelectedDate ?? DateTime.MinValue,
            ExpiryDate = ExpiryPicker.SelectedDate ?? DateTime.MinValue,
            PersonalNumber = EmptyToNull(PersonalNumberBox.Text),
            PlaceOfBirth = EmptyToNull(PlaceOfBirthBox.Text)
        };

        ResultVisas = _visas.Select(CopyVisa).ToList();
        DialogResult = true;
    }

    private static string? EmptyToNull(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
