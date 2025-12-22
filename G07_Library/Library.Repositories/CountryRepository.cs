using Microsoft.Data.SqlClient;
using Library.DTO.Shared;
using Library.Repositories.Interfaces;


namespace Library.Repositories;

internal sealed class CountryRepository : BaseRepository<CountryDto>, ICountryRepository
{
    public CountryRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
