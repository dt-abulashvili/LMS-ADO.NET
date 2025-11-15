using Library.DTO.Shared;

namespace Library.Repositories;

public sealed class CityRepository : BaseRepository<CityDto>
{
    public CityRepository(string connectionString) : base(connectionString) { }
}
