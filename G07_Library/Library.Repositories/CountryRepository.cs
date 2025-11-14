using Library.DTO.Shared;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public sealed class CountryRepository : BaseRepository<CountryDto>
{
    public CountryRepository(string connectionString) : base(connectionString) { }

    public CountryDto? GetById(int id)
    {
        SqlConnection connection = new(_connectionString);
        SqlCommand command = connection.CreateCommand();
        command.CommandText = "usp_GetCountry";
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@CountryID", id);
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new CountryDto
            {
                CountryID = reader.GetInt32(reader.GetOrdinal("CountryID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreateDate = reader.GetDateTime(reader.GetOrdinal("CreateDate")),
                UpdateDate = reader.IsDBNull(reader.GetOrdinal("UpdateDate")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdateDate"))
            };
        }

        return null;
    }
}
