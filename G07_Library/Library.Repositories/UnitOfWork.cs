using Library.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public class UnitOfWork : IUnitOfWork
{
    public SqlConnection Connection { get; }
    public SqlTransaction? Transaction { get; private set; }

    public UnitOfWork(string connectionString)
    {
        Connection = new SqlConnection(connectionString);
        Connection.Open(); //todo: discuss this

        Books = new BookRepository(this);
        Authors = new AuthorRepository(this);
        Cities = new CityRepository(this);
        Countries = new CountryRepository(this);
        Customers = new CustomerRepository(this);
        Genres = new GenreRepository(this);
        Nationalities = new NationalityRepository(this);
        Publishers = new PublisherRepository(this);
        Subscriptions = new SubscriptionRepository(this);
        Borrowings = new BorrowingRepository(this);
    }

    public IBookRepository Books { get; }
    public IAuthorRepository Authors { get; }
    public ICityRepository Cities { get; }
    public ICountryRepository Countries { get; }
    public ICustomerRepository Customers { get; }
    public IGenreRepository Genres { get; }
    public INationalityRepository Nationalities { get; }
    public IPublisherRepository Publishers { get; }
    public ISubscriptionRepository Subscriptions { get; }
    public IBorrowingRepository Borrowings { get; }

    //to do: research and implement lazy loading for repositories.

    public void BeginTransaction()
    {
        Transaction = Connection.BeginTransaction();
    }

    public void CommitTransaction()
    {
        Transaction?.Commit();
        Transaction = null;
    }

    public void RollbackTransaction()
    {
        Transaction?.Rollback();
        Transaction = null;
    }

    public void Dispose()
    {
        Transaction?.Dispose();
        if (Connection.State != ConnectionState.Closed)
            Connection.Close();
        Connection.Dispose();
    }
}
