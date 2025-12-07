using Library.DTO.People;
using Library.Repositories.Interfaces;
using Microsoft.Data.SqlClient;

namespace Library.Repositories;

public sealed class AuthorRepository : BaseRepository<AuthorDto>, IAuthorRepository 
{
    public AuthorRepository(UnitOfWork uow) : base(uow) { }
}
