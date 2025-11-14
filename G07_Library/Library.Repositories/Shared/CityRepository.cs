using Library.DTO.Shared;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories.Shared;

public sealed class CityRepository : CrudRepository<CityDto>
{
    public CityRepository(string connectionString) : base(connectionString) { }

    protected override string GetProcedureName => "usp_GetCity";
    protected override string SearchProcedureName => "usp_SearchCities";
    protected override string InsertProcedureName => "usp_InsertCity";
    protected override string UpdateProcedureName => "usp_UpdateCity";
    protected override string DeleteProcedureName => "usp_DeleteCity";

    protected override CityDto MapFromReader(SqlDataReader reader) => new()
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

    protected override SqlParameter[] GetInsertParameters(CityDto dto) => new[]
    {
        new SqlParameter("@Name", dto.Name),
        new SqlParameter("@CountryID", dto.CountryID),
        new SqlParameter("@Description", dto.Description ?? (object)DBNull.Value)
    };

    protected override SqlParameter[]? GetUpdateParameters(CityDto dto) => new[]
    {
        new SqlParameter("@CityID", dto.CityID),
        new SqlParameter("@Name", dto.Name),
        new SqlParameter("@CountryID", dto.CountryID),
        new SqlParameter("@Description", dto.Description ?? (object)DBNull.Value)
    };
}
