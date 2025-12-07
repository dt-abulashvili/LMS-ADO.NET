namespace Library.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IBookRepository Books { get; }
    IAuthorRepository Authors { get; }
    ICityRepository Cities { get; }
    ICountryRepository Countries { get; }
    ICustomerRepository Customers { get; }
    IGenreRepository Genres { get; }
    INationalityRepository Nationalities { get; }
    IPublisherRepository Publishers { get; }
    ISubscriptionRepository Subscriptions { get; }
    IBorrowingRepository Borrowings { get; }

    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
}
