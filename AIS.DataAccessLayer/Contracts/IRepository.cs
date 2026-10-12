namespace AIS.DataAccessLayer.Contracts;

public interface IRepository<T>
{
    void Add(T entity);

    void Delete(T entity);

    IEnumerable<T> ReadAll();

    T? ReadById(int id);

    void Update(T entity);
}