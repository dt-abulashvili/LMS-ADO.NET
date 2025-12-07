using Microsoft.Data.SqlClient;
using Library.DTO.Borrowing;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

public sealed class SubscriptionRepository : BaseRepository<SubscriptionDto>, ISubscriptionRepository
{
    public SubscriptionRepository(UnitOfWork uow) : base(uow) { }
}
