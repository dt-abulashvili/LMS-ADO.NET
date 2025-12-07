using Microsoft.Data.SqlClient;
using Library.DTO.Books;
using Library.Repositories.Interfaces;


namespace Library.Repositories;

public sealed class BookRepository : BaseRepository<BookDto>, IBookRepository
{
    public BookRepository(UnitOfWork uow) : base(uow) { }
}
