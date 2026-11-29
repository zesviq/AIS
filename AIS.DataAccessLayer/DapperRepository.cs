using AIS.Core;
using AIS.Core.Contracts;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Reflection;

namespace AIS.DataAccessLayer;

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

    public void Delete(T entity)
    {
        using var connection = new SqlConnection(_connectionString);

        string sql = $"DELETE FROM [{GetTableName()}] WHERE Id = @Id";

        connection.Execute(sql, new { entity.Id });
    }

    public IEnumerable<T> ReadAll()
    {
        using var connection = new SqlConnection(_connectionString);

        string sql = $"SELECT * FROM [{GetTableName()}]";

        return connection.Query<T>(sql).ToList();
    }

    public T? ReadById(int id)
    {
        using var connection = new SqlConnection(_connectionString);

        string sql = $"SELECT * FROM [{GetTableName()}] WHERE Id = @Id";

        return connection.QueryFirstOrDefault<T>(sql, new { Id = id });
    }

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