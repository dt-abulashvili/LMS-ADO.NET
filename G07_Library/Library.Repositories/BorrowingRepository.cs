using Microsoft.Data.SqlClient;
using Library.DTO.Borrowing;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

public sealed class BorrowingRepository : BaseRepository<BorrowingDto>, IBorrowingRepository
{
    public BorrowingRepository(UnitOfWork uow) : base(uow) { }
}
