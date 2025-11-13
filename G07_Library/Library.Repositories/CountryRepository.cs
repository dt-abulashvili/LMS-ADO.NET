using Library.DTO.Shared;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories
{
    public sealed class CountryRepository : BaseRepository<CountryDto>
    {
        public CountryRepository(string connectionString) : base(connectionString) { }

        public CountryDto? GetById(int id)
        {
            return ExecuteReaderSingle(
                "usp_GetCountry",
                CreateCountryDtoFromReader,
                new SqlParameter("@CountryID", id)
            );
        }

        public IEnumerable<CountryDto> Search(string text)
        {
            return ExecuteReader(
                "usp_SearchCountries",
                CreateCountryDtoFromReader,
                new SqlParameter("@SearchText", text ?? (object)DBNull.Value)
            );
        }

        public int Insert(CountryDto dto)
        {
            var outputIdParameter = new SqlParameter("@NewCountryID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteNonQuery(
                "usp_InsertCountry",
                new SqlParameter("@Name", dto.Name),
                new SqlParameter("@Description", dto.Description ?? (object)DBNull.Value),
                outputIdParameter
            );

            return (int)outputIdParameter.Value;
        }

        public void Update(CountryDto dto)
        {
            ExecuteNonQuery(
                "usp_UpdateCountry",
                new SqlParameter("@CountryID", dto.CountryID),
                new SqlParameter("@Name", dto.Name),
                new SqlParameter("@Description", dto.Description ?? (object)DBNull.Value)
            );
        }

        public void Delete(int id)
        {
            ExecuteNonQuery(
                "usp_DeleteCountry",
                new SqlParameter("@CountryID", id)
            );
        }

        private static CountryDto CreateCountryDtoFromReader(SqlDataReader reader)
        {
            return new()
            {
                CountryID = reader.GetInt32("CountryID"),
                Name = reader.GetString("Name"),
                Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                IsActive = reader.GetBoolean("IsActive"),
                CreateDate = reader.GetDateTime("CreateDate"),
                UpdateDate = reader.IsDBNull("UpdateDate") ? null : reader.GetDateTime("UpdateDate")
            };
        }
    }
}
