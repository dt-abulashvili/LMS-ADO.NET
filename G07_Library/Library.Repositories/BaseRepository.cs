using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public abstract class BaseRepository<T> where T : class, new()
{
    protected readonly string _connectionString;

    protected BaseRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrEmpty(connectionString, nameof(connectionString));
        _connectionString = connectionString;
    }

    private string EntityName => typeof(T).Name.Replace("Dto", string.Empty);

    public T? GetById(object id)
    {
        SqlConnection connection = new(_connectionString);
        SqlCommand command = connection.CreateCommand();
        command.CommandText = $"usp_Get{EntityName}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue($"@{EntityName}ID", id);
       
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
        SqlConnection connection = new(_connectionString);
        SqlCommand command = connection.CreateCommand();
        command.CommandText = $"usp_Search{EntityName}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue($"@SearchText", text);

        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        List<T> results = new();
        while (reader.Read())
        {
            results.Add(CreateEntityFromReader(reader));
        }

        return results;
    }

    public int Insert(T entity)
    {
        SqlConnection connection = new(_connectionString);
        SqlCommand command = connection.CreateCommand();
        command.CommandText = $"usp_Insert{EntityName}";
        command.CommandType = CommandType.StoredProcedure;

        var properties = typeof(T)
            .GetProperties()
            .Where(p => !(p.Name == $"{EntityName}ID") || 
                          p.Name.EndsWith("Date") || 
                          p.Name == "IsActive"
            );

        foreach (var property in properties)
        {
            var columnName = property.Name;
            var value = property.GetValue(entity) ?? DBNull.Value;
            command.Parameters.AddWithValue($"@{columnName}", value);
        }

        var idParam = new SqlParameter($"@{EntityName}ID", SqlDbType.Int)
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
        SqlConnection connection = new(_connectionString);
        SqlCommand command = connection.CreateCommand();
        command.CommandText = $"usp_Update{EntityName}";
        command.CommandType = CommandType.StoredProcedure;

        var properties = typeof(T)
            .GetProperties()
            .Where(p => !(p.Name.EndsWith("Date") ||
                          p.Name == "IsActive")
            ); 

        foreach (var property in properties)
        {
            var columnName = property.Name;
            var value = property.GetValue(entity) ?? DBNull.Value;
            command.Parameters.AddWithValue($"@{columnName}", value);
        }

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(object id)
    {
        SqlConnection connection = new(_connectionString);
        SqlCommand command = connection.CreateCommand();
        command.CommandText = $"usp_Delete{EntityName}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue($"@{EntityName}ID", id);

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static T CreateEntityFromReader(SqlDataReader reader)
    {
        T entity = new T();
        var properties = typeof(T).GetProperties();
        foreach (var property in properties)
        {
            var columnName = property.Name;
            if (!reader.IsDBNull(reader.GetOrdinal(columnName)))
            {
                var value = reader.GetValue(reader.GetOrdinal(columnName));
                property.SetValue(entity, Convert.ChangeType(value, property.PropertyType));
            }
        }

        return entity;
    }
}
