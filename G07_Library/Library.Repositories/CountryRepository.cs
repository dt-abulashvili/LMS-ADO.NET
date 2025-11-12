using Library.DTO.Shared;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories
{
    public sealed class CountryRepository 
    {
        private readonly string _connectionString;

        public CountryRepository(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            _connectionString = connectionString;
        }

        public CountryDto? GetById(int id)
        {
            SqlConnection connection = new(_connectionString);
            SqlCommand command = connection.CreateCommand();
            command.CommandText = "usp_GetCountry";
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                CountryDto dto = new()
                {
                    CountryID = reader.GetInt32("CountryID"),
                    Name = reader.GetString("Name"),
                    Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                    IsActive = reader.GetBoolean("IsActive"),
                    CreateDate = reader.GetDateTime("CreateDate"),
                    UpdateDate = reader.IsDBNull("UpdateDate") ? null : reader.GetDateTime("UpdateDate")
                };
                return dto;
            }

            return null;
        }

        public IEnumerable<CountryDto> Search(string text)
        {
            throw new NotImplementedException();
        }

        public int Insert(CountryDto dto)
        {
            SqlConnection connection = new(_connectionString);
            SqlCommand command = connection.CreateCommand();
            command.CommandText = "usp_InsertCountry";
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Name", dto.Name);
            command.Parameters.AddWithValue("@Description", dto.Description ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@IsActive", dto.IsActive);
            SqlParameter outputIdParam = new()
            {
                ParameterName = "@NewCountryID",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(outputIdParam);
            connection.Open();
            command.ExecuteNonQuery();
            int newId = (int)outputIdParam.Value;

            return newId;
        }

        public void Update(CountryDto dto)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}
