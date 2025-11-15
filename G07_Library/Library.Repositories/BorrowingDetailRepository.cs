using Library.DTO.Borrowing;

namespace Library.Repositories;

public sealed class BorrowingDetailRepository : BaseRepository<BorrowingDetailDto>
{
    public BorrowingDetailRepository(string connectionString) : base(connectionString) { }
}
