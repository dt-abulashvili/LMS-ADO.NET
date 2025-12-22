using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;
using Library.DTO.Attributes;
using Library.Extensions;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

internal abstract class BaseRepository<T> : IBaseRepository<T>
    where T : class, new()
{
    private readonly string _entityName;
    private readonly string _entityNamePlural;
    private readonly SqlConnection _connection;
    private readonly Func<SqlTransaction?> _getTransaction; //todo: it's not supported yet
    protected SqlTransaction? _transaction => _getTransaction();

    protected BaseRepository(SqlConnection connection, Func<SqlTransaction?> getTransaction)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _getTransaction = getTransaction ?? throw new ArgumentNullException(nameof(getTransaction));

        _entityName = typeof(T).Name.Replace("Dto", string.Empty);
        _entityNamePlural = _entityName.ToPlural();
    }

    public T? GetById(object id)
    {
        using SqlCommand command = _connection.CreateCommand();
        command.Transaction = _transaction;

        command.CommandText = $"usp_Get{_entityName}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue($"@{_entityName}ID", id);

        using SqlDataReader reader = command.ExecuteReader();

        if (reader.Read())
        {
            return CreateEntityFromReader(reader);
        }

        return null;
    }

    public IEnumerable<T> Search(string text)
    {
        using SqlCommand command = _connection.CreateCommand();
        command.Transaction = _transaction;

        command.CommandText = $"usp_Search{_entityNamePlural}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@SearchTerm", text);

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return CreateEntityFromReader(reader);
        }
    }

    public int Insert(T entity)
    {
        using SqlCommand command = _connection.CreateCommand();
        command.Transaction = _transaction;

        command.CommandText = $"usp_Insert{_entityName}";
        command.CommandType = CommandType.StoredProcedure;

        var properties = typeof(T)
            .GetProperties()
            .Where(p => p.GetCustomAttribute<IgnoreForInsertAttribute>() == null);

        foreach (var property in properties)
        {
            var value = property.GetValue(entity) ?? DBNull.Value;
            command.Parameters.AddWithValue($"@{property.Name}", value);
        }

        var idParam = new SqlParameter($"@{_entityName}ID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        command.Parameters.Add(idParam);

        command.ExecuteNonQuery();

        return (int)idParam.Value;
    }

    public void Update(T entity)
    {
        using SqlCommand command = _connection.CreateCommand();
        command.Transaction = _transaction;

        command.CommandText = $"usp_Update{_entityName}";
        command.CommandType = CommandType.StoredProcedure;

        var properties = typeof(T)
            .GetProperties()
            .Where(p => p.GetCustomAttribute<IgnoreForUpdateAttribute>() == null);

        foreach (var property in properties)
        {
            var value = property.GetValue(entity) ?? DBNull.Value;
            command.Parameters.AddWithValue($"@{property.Name}", value);
        }

        command.ExecuteNonQuery();
    }

    public void Delete(object id)
    {
        using SqlCommand command = _connection.CreateCommand();
        command.Transaction = _transaction;

        command.CommandText = $"usp_Delete{_entityName}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue($"@{_entityName}ID", id);

        command.ExecuteNonQuery();
    }

    private static T CreateEntityFromReader(SqlDataReader reader)
    {
        T entity = new();
        var properties = typeof(T).GetProperties();

        foreach (var property in properties)
        {
            int ordinal;
            try
            {
                ordinal = reader.GetOrdinal(property.Name);
            }
            catch (IndexOutOfRangeException)
            {
                continue;
            }

            if (reader.IsDBNull(ordinal))
            {
                property.SetValue(entity, null);
                continue;
            }

            var rawValue = reader.GetValue(ordinal);
            var targetType = Nullable.GetUnderlyingType(property.PropertyType)
                             ?? property.PropertyType;
            var safeValue = Convert.ChangeType(rawValue, targetType);
            property.SetValue(entity, safeValue);
        }

        return entity;
    }
}
