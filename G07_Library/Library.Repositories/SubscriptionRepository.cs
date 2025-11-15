using Library.DTO.Borrowing;

namespace Library.Repositories;

public sealed class SubscriptionRepository : BaseRepository<SubscriptionDto>
{
    public SubscriptionRepository(string connectionString) : base(connectionString) { }
}
