using AIS.Core;
using AIS.Core.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AIS.DataAccessLayer;

/// <summary>
/// Реализация Unit of Work для Entity Framework Core. Создаёт один DBContext
/// и передаёт его всем репозиториям, обеспечивая совместную фиксацию изменений.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly DBContext _context;
    private bool _disposed;

    public IRepository<Passport> Passports { get; }

    public IVisaRepository Visas { get; }

    public UnitOfWork()
    {
        _context = new DBContext();
        _context.Database.EnsureCreated();

        Passports = new EntityRepository<Passport>(_context);
        Visas = new EFVisaRepository(_context);
    }

    /// <summary>Фиксирует все изменения всех репозиториев одной транзакцией EF Core.</summary>
    public int SaveChanges()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        int affectedEntries = _context.SaveChanges();

        // UnitOfWork может жить столько же, сколько окно приложения. После commit
        // отсоединяем объекты, чтобы не накапливать их в ChangeTracker.
        foreach (var entry in _context.ChangeTracker.Entries().ToList())
            entry.State = EntityState.Detached;

        return affectedEntries;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _context.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
