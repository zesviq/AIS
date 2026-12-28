using System.Windows.Input;
using AIS.Core;
using AIS.Core.DTO;
using AIS.Presenter.Commands;

namespace AIS.Presenter.ViewModels;

/// <summary>ViewModel отдельного диалога редактирования визы.</summary>
public sealed class VisaEditorViewModel : ViewModelBase
{
    private readonly ViewModelManager _viewModels;

    public VisaDto Visa { get; }
    public IReadOnlyList<VisaType> VisaTypes { get; } = Array.AsReadOnly(Enum.GetValues<VisaType>());
    public IReadOnlyList<VisaStatus> VisaStatuses { get; } = Array.AsReadOnly(Enum.GetValues<VisaStatus>());
    public ICommand SaveCommand { get; }

    public VisaEditorViewModel(VisaDto? visa, ViewModelManager viewModels)
    {
        _viewModels = viewModels ?? throw new ArgumentNullException(nameof(viewModels));
        Visa = CopyVisa(visa ?? new VisaDto
        {
            Type = VisaType.Tourist,
            Status = VisaStatus.Active,
            ValidFrom = DateTime.Today,
            ValidTo = DateTime.Today
        });
        Visa.Type ??= VisaType.Tourist;
        SaveCommand = new RelayCommand(Save);
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Visa.Country) ||
            string.IsNullOrWhiteSpace(Visa.Number) ||
            Visa.Type is null ||
            Visa.ValidFrom == DateTime.MinValue ||
            Visa.ValidTo == DateTime.MinValue)
        {
            _viewModels.ShowMessage(
                "Заполните страну, номер, тип и даты действия визы.",
                "Проверка данных");
            return;
        }

        if (Visa.ValidTo < Visa.ValidFrom)
        {
            _viewModels.ShowMessage(
                "Дата окончания визы не может быть раньше даты начала.",
                "Проверка данных");
            return;
        }

        Visa.Country = Visa.Country.Trim().ToUpperInvariant();
        Visa.Number = Visa.Number.Trim();
        RequestClose(true);
    }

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
}
