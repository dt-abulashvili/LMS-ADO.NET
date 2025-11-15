using Library.DTO.People;

namespace Library.Repositories;

public sealed class AuthorRepository : BaseRepository<AuthorDto>
{
    public AuthorRepository(string connectionString) : base(connectionString) { }
}
