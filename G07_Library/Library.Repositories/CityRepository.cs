using Microsoft.Data.SqlClient;
using Library.DTO.Shared;
using Library.Repositories.Interfaces;


namespace Library.Repositories;

internal sealed class CityRepository : BaseRepository<CityDto>, ICityRepository
{
    public CityRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
