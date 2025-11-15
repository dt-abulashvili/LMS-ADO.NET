using Library.DTO.Borrowing;

namespace Library.Repositories;

public sealed class BorrowingRepository : BaseRepository<BorrowingDto>
{
    public BorrowingRepository(string connectionString) : base(connectionString) { }
}
