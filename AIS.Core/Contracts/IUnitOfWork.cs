using AIS.Core;

namespace AIS.Core.Contracts;

/// <summary>
/// Координирует репозитории и фиксирует все изменения одной операцией.
/// Репозитории, предоставленные Unit of Work, используют общий контекст данных.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<Passport> Passports { get; }

    IVisaRepository Visas { get; }

    /// <summary>
    /// Сохраняет все накопленные изменения в базе данных одной операцией.
    /// </summary>
    /// <returns>Количество затронутых записей.</returns>
    int SaveChanges();
}
