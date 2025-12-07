using Microsoft.Data.SqlClient;

namespace Library.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    SqlConnection Connection { get; }
    SqlTransaction? Transaction { get; }

    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();

    IAuthorRepository Authors { get; }
    IBookRepository Books { get; }
    IGenreRepository Genres { get; }
    ICustomerRepository Customers { get; }
    ICityRepository Cities { get; }
    INationalityRepository Nationalities { get; }
    IPublisherRepository Publishers { get; }
    ISubscriptionRepository Subscriptions { get; }
    IBorrowingRepository Borrowings { get; }
}
