using Library.DTO.Shared;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories.Shared;

public sealed class CountryRepository : CrudRepository<CountryDto>
{
    public CountryRepository(string connectionString) : base(connectionString) { }

    protected override string GetProcedureName => "usp_GetCountry";
    protected override string SearchProcedureName => "usp_SearchCountries";
    protected override string InsertProcedureName => "usp_InsertCountry";
    protected override string UpdateProcedureName => "usp_UpdateCountry";
    protected override string DeleteProcedureName => "usp_DeleteCountry";

    protected override CountryDto MapFromReader(SqlDataReader reader) => new()
    {
        CountryID = reader.GetInt32("CountryID"),
        Name = reader.GetString("Name"),
        Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
        IsActive = reader.GetBoolean("IsActive"),
        CreateDate = reader.GetDateTime("CreateDate"),
        UpdateDate = reader.IsDBNull("UpdateDate") ? null : reader.GetDateTime("UpdateDate")
    };

    protected override SqlParameter[] GetInsertParameters(CountryDto dto) => new[]
    {
        new SqlParameter("@Name", dto.Name),
        new SqlParameter("@Description", dto.Description ?? (object)DBNull.Value)
    };

    protected override SqlParameter[]? GetUpdateParameters(CountryDto dto) => new[]
    {
        new SqlParameter("@CountryID", dto.CountryID),
        new SqlParameter("@Name", dto.Name),
        new SqlParameter("@Description", dto.Description ?? (object)DBNull.Value)
    };
}
