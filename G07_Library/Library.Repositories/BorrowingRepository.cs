using Microsoft.Data.SqlClient;
using Library.DTO.Borrowing;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

internal sealed class BorrowingRepository : BaseRepository<BorrowingDto>, IBorrowingRepository
{
    public BorrowingRepository(SqlConnection connection, Func<SqlTransaction?> transaction) : base(connection, transaction) { }
}
