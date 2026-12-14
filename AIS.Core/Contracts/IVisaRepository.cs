namespace AIS.Core.Contracts;

public interface IVisaRepository : IRepository<Visa>
{
    IEnumerable<Visa> GetByPassportId(int passportId);
}