using AIS.Core;
using AIS.Core.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AIS.DataAccessLayer;

public class EntityRepository<T> : IRepository<T>
    where T : class, IDomainObject
{

    /// <summary>
    /// Инициализирует новый экземпляр репозитория, обеспечивая создание базы данных при первом использовании.
    /// </summary>
    public EntityRepository()
    {
        using var context = new DBContext();
        context.Database.EnsureCreated();
    }

    /// <summary>
    /// Добавляет новую сущность в базу данных и присваивает ей уникальный идентификатор.
    /// </summary>
    /// <param name="entity"></param>
    public void Add(T entity)
    {
        using var context = new DBContext();

        context.Set<T>().Add(entity);
        context.SaveChanges();
    }

    /// <summary>
    /// Удаляет сущность из базы данных по ее уникальному идентификатору.
    /// </summary>
    /// <param name="entity"></param>
    public void Delete(T entity)
    {
        using var context = new DBContext();

        var existing = context.Set<T>()
            .FirstOrDefault(item => item.Id == entity.Id);

        if (existing == null)
            return;

        context.Set<T>().Remove(existing);
        context.SaveChanges();
    }

    /// <summary>
    /// Возвращает все сущности из базы данных.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<T> ReadAll()
    {
        using var context = new DBContext();

        return context.Set<T>()
            .AsNoTracking()
            .ToList();
    }

    /// <summary>
    /// Возвращает сущность по её уникальному идентификатору.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public T? ReadById(int id)
    {
        using var context = new DBContext();

        return context.Set<T>()
            .AsNoTracking()
            .FirstOrDefault(item => item.Id == id);
    }

    /// <summary>
    /// Обновляет сущность в базе данных. Требует полностью нового объекта.
    /// </summary>
    /// <param name="entity"></param>
    public void Update(T entity)
    {
        using var context = new DBContext();

        context.Set<T>().Update(entity);
        context.SaveChanges();
    }
}

/// <summary>
/// Репозиторий для работы с визами, использующий Entity Framework.
/// </summary>
public class EFVisaRepository : EntityRepository<Visa>, IVisaRepository
{
    public IEnumerable<Visa> GetByPassportId(int passportId)
    {
        using var context = new DBContext();

        return context.Set<Visa>()
            .AsNoTracking()
            .Where(v => v.PassportId == passportId)
            .ToList();
    }
}