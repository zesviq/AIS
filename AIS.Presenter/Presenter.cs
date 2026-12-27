using AIS.Core;
using AIS.Core.Contracts;
using AIS.Core.DTO;
using AIS.Shared;

namespace AIS.Presenter;

/// <summary>
/// Посредник между View и Model. Не зависит от WPF, WinForms или Console.
/// </summary>
public sealed class Presenter : IDisposable
{
    private readonly IView _view;
    private readonly IApplicationModel _model;

    public Presenter(IView view, IApplicationModel model)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _model = model ?? throw new ArgumentNullException(nameof(model));

        _view.Loaded += OnLoaded;
        _view.CreatePassportRequested += OnCreatePassport;
        _view.EditPassportRequested += OnEditPassport;
        _view.DeletePassportRequested += OnDeletePassport;
        _view.ImportMrzRequested += OnImportMrz;
        _view.GroupPassportsRequested += OnGroupPassports;
        _view.RefreshRequested += OnRefresh;
        _model.OperationCompleted += OnModelOperationCompleted;
    }

    private void OnLoaded(object? sender, EventArgs e) => Refresh();

    private void OnRefresh(object? sender, EventArgs e) => Refresh();

    private void Refresh() => _view.DisplayPassports(_model.GetPassports());

    private void OnCreatePassport(object? sender, EventArgs e)
    {
        try
        {
            var result = _view.ShowPassportEditor(null, []);
            if (result is null) return;

            var created = _model.CreatePassport(result.Passport);
            SaveVisas(created.Id!.Value, [], result.Visas);
        }
        catch (Exception ex) { _view.ShowMessage(ex.Message, "Ошибка создания", true); }
    }

    private void OnEditPassport(object? sender, EventArgs e)
    {
        if (!TryGetSelected(out var selected)) return;

        try
        {
            var originalVisas = _model.GetVisas(selected.Id!.Value);
            var edited = _view.ShowPassportEditor(selected, originalVisas);
            if (edited is null) return;

            _model.UpdatePassport(selected.Id.Value, edited.Passport);
            SaveVisas(selected.Id.Value, originalVisas, edited.Visas);
        }
        catch (Exception ex) { _view.ShowMessage(ex.Message, "Ошибка изменения", true); }
    }

    private void SaveVisas(int passportId, IReadOnlyList<VisaDto> original,
        IReadOnlyList<VisaDto>? edited = null)
    {
        if (edited is null) return;
        var editedIds = edited.Where(v => v.Id.HasValue).Select(v => v.Id!.Value).ToHashSet();

        foreach (var removed in original.Where(v => v.Id.HasValue && !editedIds.Contains(v.Id.Value)))
            _model.DeleteVisa(removed.Id!.Value);

        foreach (var visa in edited)
        {
            visa.PassportId = passportId;
            if (visa.Id.HasValue) _model.UpdateVisa(visa.Id.Value, visa);
            else _model.CreateVisa(visa);
        }
    }

    private void OnDeletePassport(object? sender, EventArgs e)
    {
        if (!TryGetSelected(out var selected) || !_view.ConfirmPassportDeletion(selected))
            return;

        try { _model.DeletePassport(selected.Id!.Value); }
        catch (Exception ex) { _view.ShowMessage(ex.Message, "Ошибка удаления", true); }
    }

    private void OnImportMrz(object? sender, EventArgs e)
    {
        var input = _view.ShowMrzDialog();
        if (input is null) return;

        try
        {
            var passport = MrzParser.ParseMRZ_TD3(input.Value.FirstLine, input.Value.SecondLine);
            _model.CreatePassport(ApplicationModel.ToDto(passport));
            _view.ShowMessage("Паспорт успешно распознан и добавлен.", "Импорт MRZ");
        }
        catch (Exception ex) { _view.ShowMessage(ex.Message, "Ошибка MRZ", true); }
    }

    private void OnGroupPassports(object? sender, EventArgs e)
    {
        try { _view.DisplayGroups(_model.GroupPassportsByNationality()); }
        catch (Exception ex) { _view.ShowMessage(ex.Message, "Ошибка группировки", true); }
    }

    private bool TryGetSelected(out PassportDto passport)
    {
        int? id = _view.SelectedPassportId;
        passport = null!;
        if (id is null)
        {
            _view.ShowMessage("Сначала выберите паспорт.", "Нет выбора");
            return false;
        }

        passport = _model.GetPassport(id.Value)!;
        if (passport is null)
        {
            _view.ShowMessage("Выбранный паспорт не найден.", "Нет данных");
            return false;
        }
        return true;
    }

    private void OnModelOperationCompleted(object? sender, ModelOperationEventArgs e) => Refresh();

    public void Dispose()
    {
        _view.Loaded -= OnLoaded;
        _view.CreatePassportRequested -= OnCreatePassport;
        _view.EditPassportRequested -= OnEditPassport;
        _view.DeletePassportRequested -= OnDeletePassport;
        _view.ImportMrzRequested -= OnImportMrz;
        _view.GroupPassportsRequested -= OnGroupPassports;
        _view.RefreshRequested -= OnRefresh;
        _model.OperationCompleted -= OnModelOperationCompleted;
    }
}
