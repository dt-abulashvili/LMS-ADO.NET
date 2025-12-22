using Microsoft.Data.SqlClient;
using Library.DTO.Shared;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

internal sealed class NationalityRepository : BaseRepository<NationalityDto>, INationalityRepository
{
    public NationalityRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
