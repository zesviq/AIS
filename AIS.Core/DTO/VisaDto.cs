using AIS.Core;

namespace AIS.Core.DTO;

/// <summary>Транспортная модель визы для представления и ViewModel.</summary>
public sealed class VisaDto : ObservableDto
{
    private int? _id;
    private int _passportId;
    private string _country = string.Empty;
    private VisaType? _type;
    private string _number = string.Empty;
    private DateTime? _issueDate;
    private DateTime _validFrom = DateTime.MinValue;
    private DateTime _validTo = DateTime.MinValue;
    private VisaStatus _status = VisaStatus.Active;

    public int? Id { get => _id; set => SetProperty(ref _id, value); }
    public int PassportId { get => _passportId; set => SetProperty(ref _passportId, value); }
    public string Country { get => _country; set => SetProperty(ref _country, value); }
    public VisaType? Type { get => _type; set => SetProperty(ref _type, value); }
    public string Number { get => _number; set => SetProperty(ref _number, value); }
    public DateTime? IssueDate { get => _issueDate; set => SetProperty(ref _issueDate, value); }
    public DateTime ValidFrom { get => _validFrom; set => SetProperty(ref _validFrom, value); }
    public DateTime ValidTo { get => _validTo; set => SetProperty(ref _validTo, value); }
    public VisaStatus Status { get => _status; set => SetProperty(ref _status, value); }
}
