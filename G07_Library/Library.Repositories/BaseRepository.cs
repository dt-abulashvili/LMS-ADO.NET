using Microsoft.Data.SqlClient;
using System.Data;
using Library.Extensions;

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
    private string EntityNamePlural => Pluralizer.ToPlural(EntityName);

    public T? GetById(object id)
    {
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Get{EntityName}";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue($"@{EntityName}ID", id);
       
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
     
        return reader.Read() ? CreateEntityFromReader(reader) : null;
    }

    public IEnumerable<T> Search(string text)
    {
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Search{EntityNamePlural}";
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
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Insert{EntityName}";
        command.CommandType = CommandType.StoredProcedure;

        var properties = typeof(T)
            .GetProperties()
            .Where(p =>
                p.Name != $"{EntityName}ID" && 
                p.Name != "CreateDate" &&            
                p.Name != "UpdateDate" &&            
                p.Name != "IsActive"                 
            );

        foreach (var property in properties)
        {
            var value = property.GetValue(entity) ?? DBNull.Value;
            command.Parameters.AddWithValue($"@{property.Name}", value);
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
        using SqlConnection connection = new(_connectionString);
        using SqlCommand command = connection.CreateCommand();

        command.CommandText = $"usp_Update{EntityName}";
        command.CommandType = CommandType.StoredProcedure;

        var properties = typeof(T)
            .GetProperties()
            .Where(p =>
                p.Name != "CreateDate" &&
                p.Name != "UpdateDate" &&
                p.Name != "IsActive"
            );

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
            if (!reader.IsDBNull(reader.GetOrdinal(property.Name)))
            {
                var value = reader.GetValue(reader.GetOrdinal(property.Name));
                property.SetValue(entity, Convert.ChangeType(value, property.PropertyType));
            }
        }

        return entity;
    }
}
