using Library.DTO.Shared;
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

        return null;
    }

}
