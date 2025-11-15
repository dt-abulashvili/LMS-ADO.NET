using Library.DTO.Shared;

namespace Library.Repositories;

public sealed class CountryRepository : BaseRepository<CountryDto>
{
    public CountryRepository(string connectionString) : base(connectionString) { }
}
