using Library.DTO.Shared;

namespace Library.Repositories;

public sealed class NationalityRepository : BaseRepository<NationalityDto>
{
    public NationalityRepository(string connectionString) : base(connectionString) { }
}
