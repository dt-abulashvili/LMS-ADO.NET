using Microsoft.Data.SqlClient;
using Library.DTO.Books;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

internal sealed class BookRepository : BaseRepository<BookDto>, IBookRepository
{
    public BookRepository(SqlConnection connection) : base(connection) { }
}
