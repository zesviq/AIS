namespace AIS.Core.Contracts;

public interface IRepository<T> where T : IDomainObject
{
    void Add(T entity);

    void Delete(T entity);

    IEnumerable<T> ReadAll();

    T? ReadById(int id);

    void Update(T entity);
}