using System.ComponentModel;
using System.Windows.Input;
using AIS.Core;
using AIS.Core.Contracts;
using AIS.Core.DTO;
using AIS.Presenter.Commands;

namespace AIS.Presenter.ViewModels;

/// <summary>Главная ViewModel: список паспортов и сценарии работы с ними.</summary>
public sealed class MainViewModel : ViewModelBase, IDisposable
{
    private readonly IApplicationModel _model;
    private readonly ViewModelManager _viewModels;
    private readonly RelayCommand _editCommand;
    private readonly RelayCommand _deleteCommand;
    private PassportDto? _selectedPassport;
    private string _statusText = string.Empty;

    public BindingList<PassportDto> Passports { get; } = new();

    public PassportDto? SelectedPassport
    {
        get => _selectedPassport;
        set
        {
            if (!SetProperty(ref _selectedPassport, value))
                return;

            _editCommand.RaiseCanExecuteChanged();
            _deleteCommand.RaiseCanExecuteChanged();
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public ICommand CreatePassportCommand { get; }
    public ICommand EditPassportCommand => _editCommand;
    public ICommand DeletePassportCommand => _deleteCommand;
    public ICommand ImportMrzCommand { get; }
    public ICommand GroupPassportsCommand { get; }
    public ICommand RefreshCommand { get; }

    public MainViewModel(IApplicationModel model, ViewModelManager viewModels)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _viewModels = viewModels ?? throw new ArgumentNullException(nameof(viewModels));

        _editCommand = new RelayCommand(EditPassport, () => SelectedPassport?.Id is not null);
        _deleteCommand = new RelayCommand(DeletePassport, () => SelectedPassport?.Id is not null);
        CreatePassportCommand = new RelayCommand(CreatePassport);
        ImportMrzCommand = new RelayCommand(ImportMrz);
        GroupPassportsCommand = new RelayCommand(GroupPassports);
        RefreshCommand = new RelayCommand(Refresh);

        _model.OperationCompleted += OnModelOperationCompleted;
        Refresh();
    }

    private void Refresh()
    {
        int? selectedId = SelectedPassport?.Id;
        try
        {
            var passports = _model.GetPassports();
            Passports.RaiseListChangedEvents = false;
            Passports.Clear();
            foreach (var passport in passports)
                Passports.Add(passport);
            Passports.RaiseListChangedEvents = true;
            Passports.ResetBindings();

            SelectedPassport = selectedId is null
                ? null
                : Passports.FirstOrDefault(passport => passport.Id == selectedId);
            StatusText = $"Всего паспортов: {Passports.Count}";
        }
        catch (Exception exception)
        {
            Passports.RaiseListChangedEvents = true;
            Passports.ResetBindings();
            _viewModels.ShowMessage(exception.Message, "Ошибка загрузки", true);
        }
    }

    private void CreatePassport()
    {
        try
        {
            var editor = _viewModels.CreatePassportEditor(null, Array.Empty<VisaDto>());
            if (_viewModels.ShowDialog(editor) != true)
                return;

            var createdPassport = _model.CreatePassport(editor.Passport);
            SaveVisas(createdPassport.Id!.Value, Array.Empty<VisaDto>(), editor.Visas.ToList());
        }
        catch (Exception exception)
        {
            _viewModels.ShowMessage(exception.Message, "Ошибка создания", true);
        }
    }

    private void EditPassport()
    {
        if (!TryGetSelected(out var selected))
            return;

        try
        {
            var originalVisas = _model.GetVisas(selected.Id!.Value);
            var editor = _viewModels.CreatePassportEditor(selected, originalVisas);
            if (_viewModels.ShowDialog(editor) != true)
                return;

            _model.UpdatePassport(selected.Id.Value, editor.Passport);
            SaveVisas(selected.Id.Value, originalVisas, editor.Visas.ToList());
        }
        catch (Exception exception)
        {
            _viewModels.ShowMessage(exception.Message, "Ошибка изменения", true);
        }
    }

    private void DeletePassport()
    {
        if (!TryGetSelected(out var selected) || !_viewModels.ConfirmPassportDeletion(selected))
            return;

        try
        {
            _model.DeletePassport(selected.Id!.Value);
        }
        catch (Exception exception)
        {
            _viewModels.ShowMessage(exception.Message, "Ошибка удаления", true);
        }
    }

    private void ImportMrz()
    {
        var editor = _viewModels.CreateMrzImport();
        if (_viewModels.ShowDialog(editor) != true)
            return;

        try
        {
            var passport = MrzParser.ParseMRZ_TD3(editor.FirstLine, editor.SecondLine);
            _model.CreatePassport(ApplicationModel.ToDto(passport));
            _viewModels.ShowMessage("Паспорт успешно распознан и добавлен.", "Импорт MRZ");
        }
        catch (Exception exception)
        {
            _viewModels.ShowMessage(exception.Message, "Ошибка MRZ", true);
        }
    }

    private void GroupPassports()
    {
        try
        {
            var groups = _model.GroupPassportsByNationality();
            _viewModels.ShowDialog(_viewModels.CreateGrouping(groups));
        }
        catch (Exception exception)
        {
            _viewModels.ShowMessage(exception.Message, "Ошибка группировки", true);
        }
    }

    private bool TryGetSelected(out PassportDto passport)
    {
        passport = null!;
        if (SelectedPassport?.Id is not int id)
        {
            _viewModels.ShowMessage("Сначала выберите паспорт.", "Нет выбора");
            return false;
        }

        passport = _model.GetPassport(id)!;
        if (passport is null)
        {
            _viewModels.ShowMessage("Выбранный паспорт не найден.", "Нет данных");
            return false;
        }

        return true;
    }

    private void SaveVisas(int passportId, IReadOnlyList<VisaDto> original,
        IReadOnlyList<VisaDto> edited)
    {
        var editedIds = edited
            .Where(visa => visa.Id.HasValue)
            .Select(visa => visa.Id!.Value)
            .ToHashSet();

        foreach (var removed in original.Where(visa => visa.Id.HasValue && !editedIds.Contains(visa.Id.Value)))
            _model.DeleteVisa(removed.Id!.Value);

        foreach (var visa in edited)
        {
            visa.PassportId = passportId;
            if (visa.Id.HasValue)
                _model.UpdateVisa(visa.Id.Value, visa);
            else
                _model.CreateVisa(visa);
        }
    }

    private void OnModelOperationCompleted(object? sender, ModelOperationEventArgs eventArgs) => Refresh();

    public void Dispose() => _model.OperationCompleted -= OnModelOperationCompleted;
}
