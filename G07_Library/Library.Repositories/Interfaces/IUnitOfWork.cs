using Microsoft.Data.SqlClient;

namespace Library.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();

    IAuthorRepository AuthorRepository { get; }
    IBookRepository BookRepository { get; }
    IGenreRepository Genres { get; }
    ICustomerRepository Customers { get; }
    ICityRepository Cities { get; }
    INationalityRepository Nationalities { get; }
    IPublisherRepository Publishers { get; }
    ISubscriptionRepository Subscriptions { get; }
    IBorrowingRepository Borrowings { get; }
}
