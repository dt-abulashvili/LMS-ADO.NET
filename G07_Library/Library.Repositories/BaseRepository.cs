using Microsoft.Data.SqlClient;
using System.Data;
using Library.Extensions;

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

        return reader.Read() ? CreateEntityFromReader(reader) : null;
    }

    public IEnumerable<T> Search(string text)
    {
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Search{_entityNamePlural}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@SearchText", text);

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
            .Where(p => !GetInsertIgnoredProperties().Contains(p.Name));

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
            .Where(p => !GetUpdateIgnoredProperties().Contains(p.Name));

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
            if (!reader.IsDBNull(reader.GetOrdinal(property.Name)))
            {
                var value = reader.GetValue(reader.GetOrdinal(property.Name));
                property.SetValue(entity, Convert.ChangeType(value, property.PropertyType));
            }
        }

        return entity;
    }

    protected virtual IEnumerable<string> GetInsertIgnoredProperties()
    {
        return new List<string>
        {
            $"{_entityName}ID",
            "CreateDate",
            "UpdateDate",
            "IsActive"
        };
    }

    protected virtual IEnumerable<string> GetUpdateIgnoredProperties()
    {
        return new List<string>
        {
            "CreateDate",
            "IsActive"
        };
    }
}
