using AIS.Core.DTO;

namespace AIS.Core.Contracts;

/// <summary>Фасад бизнес-логики, доступный Presenter.</summary>
public interface IApplicationModel
{
    event EventHandler<ModelOperationEventArgs>? OperationCompleted;

    IReadOnlyList<PassportDto> GetPassports();
    PassportDto? GetPassport(int id);
    PassportDto CreatePassport(PassportDto passport);
    PassportDto? UpdatePassport(int id, PassportDto passport);
    bool DeletePassport(int id);
    IReadOnlyList<VisaDto> GetVisas(int passportId);
    VisaDto CreateVisa(VisaDto visa);
    VisaDto? UpdateVisa(int id, VisaDto visa);
    bool DeleteVisa(int id);
    IReadOnlyDictionary<string, IReadOnlyList<PassportDto>> GroupPassportsByNationality();
}

public sealed class ModelOperationEventArgs(string operation) : EventArgs
{
    public string Operation { get; } = operation;
}
