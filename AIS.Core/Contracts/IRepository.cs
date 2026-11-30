namespace AIS.Core.Contracts;

public interface IRepository<T> where T : IDomainObject
{
    /// <summary>
    /// Добавляет новый объект в репозиторий. ID объекта будет присвоен автоматически.
    /// </summary>
    /// <param name="entity">Объект для добавления</param>
    void Add(T entity);

    /// <summary>
    /// Удаляет объект из репозитория.
    /// </summary>
    /// <param name="entity">Объект для удаления</param>
    void Delete(T entity);

    /// <summary>
    /// Возвращает все объекты из репозитория.
    /// </summary>
    /// <returns>Список сущностей</returns>
    IEnumerable<T> ReadAll();

    T? ReadById(int id);

    void Update(T entity);
}