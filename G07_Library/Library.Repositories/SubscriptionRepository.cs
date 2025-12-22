using Microsoft.Data.SqlClient;
using Library.DTO.Borrowing;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

internal sealed class SubscriptionRepository : BaseRepository<SubscriptionDto>, ISubscriptionRepository
{
    public SubscriptionRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
