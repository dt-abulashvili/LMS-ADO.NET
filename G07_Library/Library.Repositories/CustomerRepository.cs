using Library.DTO.People;

namespace Library.Repositories;

public sealed class CustomerRepository : BaseRepository<CustomerDto>
{
    public CustomerRepository(string connectionString) : base(connectionString) { }
}
