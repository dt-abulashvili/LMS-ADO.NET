using Microsoft.Data.SqlClient;
using Library.DTO.Books;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

internal sealed class PublisherRepository : BaseRepository<PublisherDto>, IPublisherRepository
{
    public PublisherRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
