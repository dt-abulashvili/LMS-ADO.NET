using Library.DTO.Books;

namespace Library.Repositories;

public sealed class BookRepository : BaseRepository<BookDto>
{
    public BookRepository(string connectionString) : base(connectionString) { }
}
