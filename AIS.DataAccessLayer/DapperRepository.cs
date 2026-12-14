using AIS.Core;
using AIS.Core.Contracts;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Reflection;

namespace AIS.DataAccessLayer;

/// <summary>
/// Репозиторий для работы с сущностями, использующий Dapper для доступа к базе данных.
/// </summary>
/// <typeparam name="T"></typeparam>
public class DapperRepository<T> : IRepository<T>
    where T : class, IDomainObject
{
    private readonly string _connectionString = CreateConnectionString();

    private static string CreateConnectionString()
    {
        string databasePath = Path.Combine(
            AppContext.BaseDirectory,
            "AIS.mdf"
        );

        return $@"Data Source=(LocalDB)\MSSQLLocalDB;
                AttachDbFilename={databasePath};
                Integrated Security=True";
    }

    private string GetTableName()
    {
        if (typeof(T) == typeof(Passport))
            return "Passports";

        if (typeof(T) == typeof(Visa))
            return "Visas";

        throw new NotSupportedException(
            $"Тип {typeof(T).Name} не поддерживается");
    }

    private PropertyInfo[] GetProperties()
    {
        return typeof(T)
            .GetProperties()
            .Where(property => property.Name != nameof(IDomainObject.Id))
            .ToArray();
    }

    /// <summary>
    /// Добавляет новую сущность в базу данных и присваивает ей уникальный идентификатор.
    /// </summary>
    /// <param name="entity">Сущность для добавления</param>
    public void Add(T entity)
    {
        using var connection = new SqlConnection(_connectionString);

        var properties = GetProperties();

        string columns = string.Join(
            ", ",
            properties.Select(property => $"[{property.Name}]"));

        string parameters = string.Join(
            ", ",
            properties.Select(property => $"@{property.Name}"));

        string sql = $"""
            INSERT INTO [{GetTableName()}] ({columns})
            OUTPUT INSERTED.Id
            VALUES ({parameters});
            """;

        int newId = connection.QuerySingle<int>(sql, entity);
        entity.Id = newId;
    }

    /// <summary>
    /// Удаляет сущность из базы данных по ее уникальному идентификатору.
    /// </summary>
    /// <param name="entity">Сущность для удаления</param>
    public void Delete(T entity)
    {
        using var connection = new SqlConnection(_connectionString);

        string sql = $"DELETE FROM [{GetTableName()}] WHERE Id = @Id";

        connection.Execute(sql, new { entity.Id });
    }

    /// <summary>
    /// Возвращает все сущности из базы данных.
    /// </summary>
    /// <returns>Список сущностей</returns>
    public IEnumerable<T> ReadAll()
    {
        using var connection = new SqlConnection(_connectionString);

        string sql = $"SELECT * FROM [{GetTableName()}]";

        return connection.Query<T>(sql).ToList();
    }

    /// <summary>
    /// Возвращает сущность по её уникальному идентификатору.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public T? ReadById(int id)
    {
        using var connection = new SqlConnection(_connectionString);

        string sql = $"SELECT * FROM [{GetTableName()}] WHERE Id = @Id";

        return connection.QueryFirstOrDefault<T>(sql, new { Id = id });
    }

    /// <summary>
    /// Обновляет сущность в базе данных. Требует полностью нового объекта.
    /// </summary>
    /// <param name="entity"></param>
    public void Update(T entity)
    {
        using var connection = new SqlConnection(_connectionString);

        var properties = GetProperties();

        string setClause = string.Join(
            ", ",
            properties.Select(property => $"[{property.Name}] = @{property.Name}"));

        string sql =
            $"UPDATE [{GetTableName()}] SET {setClause} WHERE Id = @Id";

        connection.Execute(sql, entity);
    }
}

/// <summary>
/// Репозиторий для работы с визами, использующий Dapper для доступа к базе данных.
/// </summary>
public class DapperVisaRepository : DapperRepository<Visa>, IVisaRepository
{
    private readonly string _connectionString;

    public DapperVisaRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<Visa> GetByPassportId(int passportId)
    {
        using var connection = new SqlConnection(_connectionString);

        const string sql = """
            SELECT *
            FROM Visas
            WHERE PassportId = @PassportId
            """;

        return connection.Query<Visa>(sql, new { PassportId = passportId });
    }
}