using AIS.Core;
using System.Windows;

namespace AIS.Wpf;

/// <summary>
/// Окно создания и редактирования паспорта.
/// При успешном сохранении предоставляет заполненный объект
/// через свойство ResultPassport и возвращает DialogResult = true.
/// </summary>
public partial class PassportWindow : Window
{
    /// <summary>
    /// Паспорт, сформированный после проверки введённых данных.
    /// Если пользователь отменил операцию или данные не сохранены, значение равно null.
    /// </summary>
    public Passport? ResultPassport { get; private set; }

    /// <summary>
    /// Инициализирует форму и заполняет список типов документов.
    /// Если передан существующий паспорт, переносит его значения в поля формы.
    /// </summary>
    /// <param name="passport">Паспорт для редактирования; null при создании нового.</param>
    public PassportWindow(Passport? passport = null)
    {
        InitializeComponent();

        TypeBox.ItemsSource = Enum.GetValues<DocumentTypes.DocumentType>();
        TypeBox.SelectedItem = passport?.Type ?? DocumentTypes.DocumentType.NationalPassport;

        if (passport is null)
            return;

        // Костыль. Было добавлено не сразу. Чтобы не сломать совместимость, установлено как Today.
        passport.DateOfIssue = DateTime.Today();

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

    /// <summary>
    /// Преобразует DateTime.MinValue в null для элемента DatePicker,
    /// поскольку минимальная дата используется моделью как признак отсутствия значения.
    /// </summary>
    /// <param name="value">Дата из модели паспорта.</param>
    /// <returns>Дата для DatePicker либо null, если дата не задана.</returns>
    private static DateTime? ValidDate(DateTime value) =>
        value == DateTime.MinValue ? null : value;

    /// <summary>
    /// Проверяет обязательные поля, собирает объект Passport из значений формы
    /// и закрывает диалог с положительным результатом.
    /// </summary>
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

        DialogResult = true;
    }

    /// <summary>
    /// Возвращает null для пустой или состоящей из пробелов строки,
    /// в противном случае возвращает строку без пробелов по краям.
    /// </summary>
    /// <param name="value">Исходное текстовое значение.</param>
    /// <returns>Очищенная строка либо null.</returns>
    private static string? EmptyToNull(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
