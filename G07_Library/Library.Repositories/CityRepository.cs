using Library.DTO.Shared;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories
{
    public sealed class CityRepository : BaseRepository<CityDto>
    {
        public CityRepository(string connectionString) : base(connectionString) { }

        public CityDto? GetById(int id)
        {
            return ExecuteReaderSingle(
                "usp_GetCity",
                CreateCityDtoFromReader,
                new SqlParameter("@CityID", id)
            );
        }

        public IEnumerable<CityDto> Search(string text)
        {
            return ExecuteReader(
                "usp_SearchCities",
                CreateCityDtoFromReader,
                new SqlParameter("@SearchText", text ?? (object)DBNull.Value)
            );
        }

        public int Insert(CityDto dto)
        {
            var outputIdParameter = new SqlParameter("@NewCityID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteNonQuery(
                "usp_InsertCity",
                new SqlParameter("@Name", dto.Name),
                new SqlParameter("@CountryID", dto.CountryID),
                new SqlParameter("@Description", dto.Description ?? (object)DBNull.Value),
                outputIdParameter
            );

            return (int)outputIdParameter.Value;
        }

        public void Update(CityDto dto)
        {
            ExecuteNonQuery(
                "usp_UpdateCity",
                new SqlParameter("@CityID", dto.CityID),
                new SqlParameter("@Name", dto.Name),
                new SqlParameter("@CountryID", dto.CountryID),
                new SqlParameter("@Description", dto.Description ?? (object)DBNull.Value)
            );
        }

        public void Delete(int id)
        {
            ExecuteNonQuery(
                "usp_DeleteCity",
                new SqlParameter("@CityID", id)
            );
        }

        private static CityDto CreateCityDtoFromReader(SqlDataReader reader)
        {
            return new()
            {
                CityID = reader.GetInt32("CityID"),
                Name = reader.GetString("Name"),
                CountryID = reader.GetInt32("CountryID"),
                CountryName = reader.GetString("CountryName"),
                Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                IsActive = reader.GetBoolean("IsActive"),
                CreateDate = reader.GetDateTime("CreateDate"),
                UpdateDate = reader.IsDBNull("UpdateDate") ? null : reader.GetDateTime("UpdateDate")
            };
        }
    }
}
