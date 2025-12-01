using Library.DTO.Attributes;
using Library.Extensions;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection;

namespace Library.Repositories;

public abstract class BaseRepository<T> where T : class, new()
{
    private readonly string _connectionString;
    private readonly string _entityName;
    private readonly string _entityNamePlural;

    protected BaseRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrEmpty(connectionString, nameof(connectionString));
        _connectionString = connectionString;
        _entityName = typeof(T).Name.Replace("Dto", string.Empty);
        _entityNamePlural = _entityName.ToPlural();
    }

    public T? GetById(object id)
    {
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Get{_entityName}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue($"@{_entityName}ID", id);

        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        if (reader.Read())
        {
            return CreateEntityFromReader(reader);
        }

        return null;
    }

    public IEnumerable<T> Search(string text)
    {
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Search{_entityNamePlural}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@SearchTerm", text);

        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            yield return CreateEntityFromReader(reader);
        }
    }

    public int Insert(T entity)
    {
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Insert{_entityName}";
        command.CommandType = CommandType.StoredProcedure;

        var properties = typeof(T)
            .GetProperties()
            .Where(p => p.GetCustomAttribute<IgnoreForInsertAttribute>() == null);

        foreach (var property in properties)
        {
            var value = property.GetValue(entity) ?? DBNull.Value;

            if (value == null)
                continue;

            command.Parameters.AddWithValue($"@{property.Name}", value);
        }

        var idParam = new SqlParameter($"@{_entityName}ID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        command.Parameters.Add(idParam);

        connection.Open();
        command.ExecuteNonQuery();

        return (int)idParam.Value;
    }

    public void Update(T entity)
    {
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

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

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(object id)
    {
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Delete{_entityName}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue($"@{_entityName}ID", id);

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static T CreateEntityFromReader(SqlDataReader reader)
    {
        T entity = new T();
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
