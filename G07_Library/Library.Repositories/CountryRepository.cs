using Microsoft.Data.SqlClient;
using Library.DTO.Shared;
using Library.Repositories.Interfaces;


namespace Library.Repositories;

public sealed class CountryRepository : BaseRepository<CountryDto>, ICountryRepository
{
    public CountryRepository(UnitOfWork uow) : base(uow) { }
}
