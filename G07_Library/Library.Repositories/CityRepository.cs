using Microsoft.Data.SqlClient;
using Library.DTO.Shared;
using Library.Repositories.Interfaces;


namespace Library.Repositories;

public sealed class CityRepository : BaseRepository<CityDto>, ICityRepository
{
    public CityRepository(UnitOfWork uow) : base(uow) { }
}
