using Microsoft.Data.SqlClient;
using Library.DTO.Books;
using Library.Repositories.Interfaces;


namespace Library.Repositories;

internal sealed class GenreRepository : BaseRepository<GenreDto>, IGenreRepository
{
    public GenreRepository(SqlConnection connection) : base(connection) { }
}
