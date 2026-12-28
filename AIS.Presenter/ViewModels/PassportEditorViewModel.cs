using System.ComponentModel;
using System.Windows.Input;
using AIS.Core;
using AIS.Core.DTO;
using AIS.Presenter.Commands;

namespace AIS.Presenter.ViewModels;

/// <summary>ViewModel формы создания/редактирования паспорта и списка его виз.</summary>
public sealed class PassportEditorViewModel : ViewModelBase
{
    private readonly ViewModelManager _viewModels;
    private readonly RelayCommand _editVisaCommand;
    private readonly RelayCommand _deleteVisaCommand;
    private VisaDto? _selectedVisa;
    private DateTime? _dateOfBirth;
    private DateTime? _dateOfIssue;
    private DateTime? _expiryDate;

    public PassportDto Passport { get; }
    public BindingList<VisaDto> Visas { get; } = new();
    public IReadOnlyList<DocumentTypes.DocumentType> PassportTypes { get; } =
        Array.AsReadOnly(Enum.GetValues<DocumentTypes.DocumentType>());

    public VisaDto? SelectedVisa
    {
        get => _selectedVisa;
        set
        {
            if (!SetProperty(ref _selectedVisa, value))
                return;

            _editVisaCommand.RaiseCanExecuteChanged();
            _deleteVisaCommand.RaiseCanExecuteChanged();
        }
    }

    public DateTime? DateOfBirth
    {
        get => _dateOfBirth;
        set => SetProperty(ref _dateOfBirth, value);
    }

    public DateTime? DateOfIssue
    {
        get => _dateOfIssue;
        set => SetProperty(ref _dateOfIssue, value);
    }

    public DateTime? ExpiryDate
    {
        get => _expiryDate;
        set => SetProperty(ref _expiryDate, value);
    }

    public ICommand AddVisaCommand { get; }
    public ICommand EditVisaCommand => _editVisaCommand;
    public ICommand DeleteVisaCommand => _deleteVisaCommand;
    public ICommand SaveCommand { get; }

    public PassportEditorViewModel(PassportDto? passport, IReadOnlyList<VisaDto> visas,
        ViewModelManager viewModels)
    {
        _viewModels = viewModels ?? throw new ArgumentNullException(nameof(viewModels));
        Passport = CopyPassport(passport ?? new PassportDto());
        _dateOfBirth = OptionalDate(Passport.DateOfBirth);
        _dateOfIssue = OptionalDate(Passport.DateOfIssue);
        _expiryDate = OptionalDate(Passport.ExpiryDate);

        foreach (var visa in visas)
            Visas.Add(CopyVisa(visa));

        _editVisaCommand = new RelayCommand(EditVisa, () => SelectedVisa is not null);
        _deleteVisaCommand = new RelayCommand(DeleteVisa, () => SelectedVisa is not null);
        AddVisaCommand = new RelayCommand(AddVisa);
        SaveCommand = new RelayCommand(Save);
    }

    private void AddVisa()
    {
        var draft = new VisaDto
        {
            PassportId = Passport.Id ?? 0,
            Type = VisaType.Tourist,
            Status = VisaStatus.Active,
            ValidFrom = DateTime.Today,
            ValidTo = DateTime.Today
        };
        var editor = _viewModels.CreateVisaEditor(draft);
        if (_viewModels.ShowDialog(editor) != true)
            return;

        Visas.Add(editor.Visa);
        SelectedVisa = editor.Visa;
    }

    private void EditVisa()
    {
        if (SelectedVisa is null)
            return;

        var source = SelectedVisa;
        var editor = _viewModels.CreateVisaEditor(source);
        if (_viewModels.ShowDialog(editor) != true)
            return;

        var updated = editor.Visa;
        updated.Id = source.Id;
        updated.PassportId = source.PassportId;
        var index = Visas.IndexOf(source);
        if (index >= 0)
        {
            Visas[index] = updated;
            SelectedVisa = updated;
        }
    }

    private void DeleteVisa()
    {
        if (SelectedVisa is null || !_viewModels.ConfirmVisaDeletion(SelectedVisa))
            return;

        Visas.Remove(SelectedVisa);
        SelectedVisa = null;
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Passport.Surname) ||
            string.IsNullOrWhiteSpace(Passport.GivenNames) ||
            string.IsNullOrWhiteSpace(Passport.PassportNumber) ||
            string.IsNullOrWhiteSpace(Passport.Nationality))
        {
            _viewModels.ShowMessage(
                "Заполните фамилию, имя, номер паспорта и гражданство.",
                "Проверка данных");
            return;
        }

        Passport.Surname = Passport.Surname.Trim();
        Passport.GivenNames = Passport.GivenNames.Trim();
        Passport.PassportNumber = Passport.PassportNumber.Trim();
        Passport.Nationality = Passport.Nationality.Trim().ToUpperInvariant();
        Passport.IssuingAuthority = EmptyToNull(Passport.IssuingAuthority);
        Passport.Sex = EmptyToNull(Passport.Sex?.Trim().ToUpperInvariant());
        Passport.PersonalNumber = EmptyToNull(Passport.PersonalNumber);
        Passport.PlaceOfBirth = EmptyToNull(Passport.PlaceOfBirth);
        Passport.DateOfBirth = DateOfBirth ?? DateTime.MinValue;
        Passport.DateOfIssue = DateOfIssue ?? DateTime.MinValue;
        Passport.ExpiryDate = ExpiryDate ?? DateTime.MinValue;

        RequestClose(true);
    }

    private static PassportDto CopyPassport(PassportDto source) => new()
    {
        Id = source.Id,
        Type = source.Type,
        IssuingAuthority = source.IssuingAuthority,
        Surname = source.Surname,
        GivenNames = source.GivenNames,
        PassportNumber = source.PassportNumber,
        Nationality = source.Nationality,
        Sex = source.Sex,
        PlaceOfBirth = source.PlaceOfBirth,
        PersonalNumber = source.PersonalNumber,
        DateOfIssue = source.DateOfIssue,
        ExpiryDate = source.ExpiryDate,
        DateOfBirth = source.DateOfBirth
    };

    private static VisaDto CopyVisa(VisaDto source) => new()
    {
        Id = source.Id,
        PassportId = source.PassportId,
        Country = source.Country,
        Type = source.Type,
        Number = source.Number,
        IssueDate = source.IssueDate,
        ValidFrom = source.ValidFrom,
        ValidTo = source.ValidTo,
        Status = source.Status
    };

    private static DateTime? OptionalDate(DateTime value) =>
        value == DateTime.MinValue ? null : value;

    private static string? EmptyToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
