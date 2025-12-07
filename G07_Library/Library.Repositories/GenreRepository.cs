using Microsoft.Data.SqlClient;
using Library.DTO.Books;
using Library.Repositories.Interfaces;


namespace Library.Repositories;

public sealed class GenreRepository : BaseRepository<GenreDto>, IGenreRepository
{
    public GenreRepository(UnitOfWork uow) : base(uow) { }
}
