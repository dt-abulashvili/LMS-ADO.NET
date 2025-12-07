using Microsoft.Data.SqlClient;
using Library.DTO.Books;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

public sealed class PublisherRepository : BaseRepository<PublisherDto>, IPublisherRepository
{
    public PublisherRepository(UnitOfWork uow) : base(uow) { }
}
