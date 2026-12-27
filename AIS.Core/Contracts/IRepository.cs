namespace AIS.Core.Contracts;

/// <summary>
/// Универсальный CRUD-контракт для сущностей предметной области.
/// Конкретная реализация определяет способ хранения данных.
/// </summary>
public interface IRepository<T> where T : IDomainObject
{
    /// <summary>Добавляет новый объект. Идентификатор присваивается хранилищем.</summary>
    void Add(T entity);

    /// <summary>Удаляет переданный объект.</summary>
    void Delete(T entity);

    /// <summary>Возвращает все объекты данного типа.</summary>
    IEnumerable<T> ReadAll();

    /// <summary>Возвращает объект по идентификатору или null, если он отсутствует.</summary>
    T? ReadById(int id);

    /// <summary>Обновляет переданный объект.</summary>
    void Update(T entity);
}
