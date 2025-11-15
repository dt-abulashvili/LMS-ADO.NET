using Library.DTO.Books;

namespace Library.Repositories;

public sealed class PublisherRepository : BaseRepository<PublisherDto>
{
    public PublisherRepository(string connectionString) : base(connectionString) { }
}
