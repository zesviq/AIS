using AIS.Core.Contracts;
using AIS.Core.DTO;

namespace AIS.Core;

/// <summary>
/// Адаптер между доменной бизнес-логикой и Presenter.
/// Преобразует доменные объекты в DTO и сообщает об окончании операций.
/// </summary>
public sealed class ApplicationModel : IApplicationModel
{
    private readonly BusinessLogic _businessLogic;

    public event EventHandler<ModelOperationEventArgs>? OperationCompleted;

    public ApplicationModel(BusinessLogic businessLogic)
    {
        _businessLogic = businessLogic ?? throw new ArgumentNullException(nameof(businessLogic));
    }

    public IReadOnlyList<PassportDto> GetPassports() =>
        _businessLogic.GetPassports().Select(ToDto).ToList();

    public PassportDto? GetPassport(int id)
    {
        var passport = _businessLogic.GetPassport(id);
        return passport is null ? null : ToDto(passport);
    }

    public PassportDto CreatePassport(PassportDto dto)
    {
        var result = _businessLogic.CreatePassport(ToEntity(dto));
        Notify(nameof(CreatePassport));
        return ToDto(result);
    }

    public PassportDto? UpdatePassport(int id, PassportDto dto)
    {
        var result = _businessLogic.UpdatePassport(id, ToEntity(dto));
        if (result is not null) Notify(nameof(UpdatePassport));
        return result is null ? null : ToDto(result);
    }

    public bool DeletePassport(int id)
    {
        bool result = _businessLogic.DeletePassport(id);
        if (result) Notify(nameof(DeletePassport));
        return result;
    }

    public IReadOnlyList<VisaDto> GetVisas(int passportId) =>
        _businessLogic.GetVisas(passportId).Select(ToDto).ToList();

    public VisaDto CreateVisa(VisaDto dto)
    {
        var result = _businessLogic.CreateVisa(ToEntity(dto));
        Notify(nameof(CreateVisa));
        return ToDto(result);
    }

    public VisaDto? UpdateVisa(int id, VisaDto dto)
    {
        var result = _businessLogic.UpdateVisa(id, ToEntity(dto));
        if (result is not null) Notify(nameof(UpdateVisa));
        return result is null ? null : ToDto(result);
    }

    public bool DeleteVisa(int id)
    {
        bool result = _businessLogic.DeleteVisa(id);
        if (result) Notify(nameof(DeleteVisa));
        return result;
    }

    public IReadOnlyDictionary<string, IReadOnlyList<PassportDto>> GroupPassportsByNationality() =>
        _businessLogic.GroupPassportsByNationality()
            .ToDictionary(
                pair => pair.Key,
                pair => (IReadOnlyList<PassportDto>)pair.Value.Select(ToDto).ToList());

    private void Notify(string operation) =>
        OperationCompleted?.Invoke(this, new ModelOperationEventArgs(operation));

    public static PassportDto ToDto(Passport p) => new()
    {
        Id = p.Id, Type = p.Type, IssuingAuthority = p.IssuingAuthority,
        Surname = p.Surname, GivenNames = p.GivenNames, PassportNumber = p.PassportNumber,
        Nationality = p.Nationality, Sex = p.Sex, PlaceOfBirth = p.PlaceOfBirth,
        PersonalNumber = p.PersonalNumber, DateOfIssue = p.DateOfIssue,
        ExpiryDate = p.ExpiryDate, DateOfBirth = p.DateOfBirth
    };

    public static Passport ToEntity(PassportDto p) => new()
    {
        Id = p.Id, Type = p.Type, IssuingAuthority = p.IssuingAuthority,
        Surname = p.Surname, GivenNames = p.GivenNames, PassportNumber = p.PassportNumber,
        Nationality = p.Nationality, Sex = p.Sex, PlaceOfBirth = p.PlaceOfBirth,
        PersonalNumber = p.PersonalNumber, DateOfIssue = p.DateOfIssue,
        ExpiryDate = p.ExpiryDate, DateOfBirth = p.DateOfBirth
    };

    public static VisaDto ToDto(Visa v) => new()
    {
        Id = v.Id, PassportId = v.PassportId, Country = v.Country, Type = v.Type,
        Number = v.Number, IssueDate = v.IssueDate, ValidFrom = v.ValidFrom,
        ValidTo = v.ValidTo, Status = v.Status
    };

    public static Visa ToEntity(VisaDto v) => new()
    {
        Id = v.Id, PassportId = v.PassportId, Country = v.Country, Type = v.Type,
        Number = v.Number, IssueDate = v.IssueDate, ValidFrom = v.ValidFrom,
        ValidTo = v.ValidTo, Status = v.Status
    };
}
