using AIS.Core;
using AIS.Core.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AIS.DataAccessLayer;

/// <summary>
/// Базовый EF Core репозиторий. Контекст передаётся извне, поэтому все репозитории
/// одного UnitOfWork работают с одной сессией и сохраняются совместно.
/// </summary>
public class EntityRepository<T> : IRepository<T>
    where T : class, IDomainObject
{
    protected readonly DBContext Context;

    public EntityRepository(DBContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>Добавляет сущность в общий контекст. Фиксация выполняется в UnitOfWork.</summary>
    public void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Context.Set<T>().Add(entity);
    }

    /// <summary>Помечает сущность для удаления в общем контексте.</summary>
    public void Delete(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Context.Set<T>().Remove(entity);
    }

    /// <summary>Возвращает все сущности без отслеживания изменений.</summary>
    public IEnumerable<T> ReadAll()
    {
        return Context.Set<T>()
            .AsNoTracking()
            .ToList();
    }

    /// <summary>Возвращает сущность по идентификатору без отслеживания изменений.</summary>
    public T? ReadById(int id)
    {
        return Context.Set<T>()
            .AsNoTracking()
            .FirstOrDefault(item => item.Id == id);
    }

    /// <summary>Помечает сущность для обновления; фиксация выполняется в UnitOfWork.</summary>
    public void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Context.Set<T>().Update(entity);
    }
}

/// <summary>Репозиторий виз, использующий тот же контекст, что и остальные репозитории UnitOfWork.</summary>
public class EFVisaRepository : EntityRepository<Visa>, IVisaRepository
{
    public EFVisaRepository(DBContext context) : base(context)
    {
    }

    public IEnumerable<Visa> GetByPassportId(int passportId)
    {
        return Context.Set<Visa>()
            .AsNoTracking()
            .Where(visa => visa.PassportId == passportId)
            .ToList();
    }
}
