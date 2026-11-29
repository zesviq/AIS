using AIS.Core;
using AIS.Core.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AIS.DataAccessLayer;

public class EntityRepository<T> : IRepository<T>
    where T : class, IDomainObject
{
    public EntityRepository()
    {
        using var context = new DBContext();
        context.Database.EnsureCreated();
    }

    public void Add(T entity)
    {
        using var context = new DBContext();

        context.Set<T>().Add(entity);
        context.SaveChanges();
    }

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

    public IEnumerable<T> ReadAll()
    {
        using var context = new DBContext();

        return context.Set<T>()
            .AsNoTracking()
            .ToList();
    }

    public T? ReadById(int id)
    {
        using var context = new DBContext();

        return context.Set<T>()
            .AsNoTracking()
            .FirstOrDefault(item => item.Id == id);
    }

    public void Update(T entity)
    {
        using var context = new DBContext();

        context.Set<T>().Update(entity);
        context.SaveChanges();
    }
}