using Microsoft.Data.SqlClient;
using Library.DTO.Shared;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

public sealed class NationalityRepository : BaseRepository<NationalityDto>, INationalityRepository
{
    public NationalityRepository(UnitOfWork uow) : base(uow) { }
}
