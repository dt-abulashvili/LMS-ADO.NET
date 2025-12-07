using Microsoft.Data.SqlClient;
using Library.DTO.People;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

public sealed class CustomerRepository : BaseRepository<CustomerDto>, ICustomerRepository
{
    public CustomerRepository(UnitOfWork uow) : base(uow) { }
}
