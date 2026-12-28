using AIS.Core;

namespace AIS.Core.DTO;

/// <summary>Транспортная модель паспорта для представления и ViewModel.</summary>
public sealed class PassportDto : ObservableDto
{
    private int? _id;
    private DocumentTypes.DocumentType _type = DocumentTypes.DocumentType.NationalPassport;
    private string? _issuingAuthority;
    private string _surname = string.Empty;
    private string _givenNames = string.Empty;
    private string _passportNumber = string.Empty;
    private string _nationality = string.Empty;
    private string? _sex;
    private string? _placeOfBirth;
    private string? _personalNumber;
    private DateTime _dateOfIssue = DateTime.MinValue;
    private DateTime _expiryDate = DateTime.MinValue;
    private DateTime _dateOfBirth = DateTime.MinValue;

    public int? Id { get => _id; set => SetProperty(ref _id, value); }
    public DocumentTypes.DocumentType Type { get => _type; set => SetProperty(ref _type, value); }
    public string? IssuingAuthority { get => _issuingAuthority; set => SetProperty(ref _issuingAuthority, value); }
    public string Surname { get => _surname; set => SetProperty(ref _surname, value); }
    public string GivenNames { get => _givenNames; set => SetProperty(ref _givenNames, value); }
    public string PassportNumber { get => _passportNumber; set => SetProperty(ref _passportNumber, value); }
    public string Nationality { get => _nationality; set => SetProperty(ref _nationality, value); }
    public string? Sex { get => _sex; set => SetProperty(ref _sex, value); }
    public string? PlaceOfBirth { get => _placeOfBirth; set => SetProperty(ref _placeOfBirth, value); }
    public string? PersonalNumber { get => _personalNumber; set => SetProperty(ref _personalNumber, value); }
    public DateTime DateOfIssue { get => _dateOfIssue; set => SetProperty(ref _dateOfIssue, value); }
    public DateTime ExpiryDate { get => _expiryDate; set => SetProperty(ref _expiryDate, value); }
    public DateTime DateOfBirth { get => _dateOfBirth; set => SetProperty(ref _dateOfBirth, value); }
}
