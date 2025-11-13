using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories
{
    public abstract class BaseRepository<TDto>
    {
        protected readonly string _connectionString;

        protected BaseRepository(string connectionString)
        {
            ArgumentException.ThrowIfNullOrEmpty(connectionString, nameof(connectionString));
            _connectionString = connectionString;
        }

        protected SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        protected SqlCommand CreateCommand(SqlConnection connection, string procedureName, params SqlParameter[] parameters)
        {
            var command = connection.CreateCommand();
            command.CommandText = procedureName;
            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            return command;
        }

        protected TDto? ExecuteReaderSingle(string procedureName, Func<SqlDataReader, TDto> mapFunction, params SqlParameter[] parameters)
        {
            using SqlConnection connection = CreateConnection();
            using SqlCommand command = CreateCommand(connection, procedureName, parameters);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return mapFunction(reader);
            }
            return default;
        }


        protected IEnumerable<TDto> ExecuteReader(string procedureName, Func<SqlDataReader, TDto> mapFunction, params SqlParameter[] parameters)
        {
            using SqlConnection connection = CreateConnection();
            using SqlCommand command = CreateCommand(connection, procedureName, parameters);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                yield return mapFunction(reader);
            }
        }

        protected int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using SqlConnection connection = CreateConnection();
            using SqlCommand command = CreateCommand(connection, procedureName, parameters);
            connection.Open();
            return command.ExecuteNonQuery();
        }
    }
}
