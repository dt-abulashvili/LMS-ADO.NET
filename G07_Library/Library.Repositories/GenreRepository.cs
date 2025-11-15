using Library.DTO.Books;

namespace Library.Repositories;

public sealed class GenreRepository : BaseRepository<GenreDto>
{
    public GenreRepository(string connectionString) : base(connectionString) { }
}
