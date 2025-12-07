using Library.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public class UnitOfWork : IUnitOfWork
{
    public SqlConnection Connection { get; }
    public SqlTransaction? Transaction { get; private set; }

    private AuthorRepository? _authors;
    private BookRepository? _books;
    private GenreRepository? _genres;
    private CustomerRepository? _customers;
    private CityRepository? _cities;
    private CountryRepository? _countries;
    private NationalityRepository? _nationalities;
    private PublisherRepository? _publishers;
    private SubscriptionRepository? _subscriptions;
    private BorrowingRepository? _borrowings;

    public UnitOfWork(string connectionString)
    {
        Connection = new SqlConnection(connectionString);
        Connection.Open(); //to do: discuss this
    }

    public IAuthorRepository Authors =>
        _authors ??= new AuthorRepository(this);

    public IBookRepository Books =>
        _books ??= new BookRepository(this);

    public IGenreRepository Genres =>
        _genres ??= new GenreRepository(this);

    public ICustomerRepository Customers =>
        _customers ??= new CustomerRepository(this);

    public ICityRepository Cities =>
        _cities ??= new CityRepository(this);

    public ICountryRepository Countries =>
        _countries ??= new CountryRepository(this);

    public INationalityRepository Nationalities =>
        _nationalities ??= new NationalityRepository(this);

    public IPublisherRepository Publishers => 
        _publishers ??= new PublisherRepository(this);

    public ISubscriptionRepository Subscriptions => 
        _subscriptions ??= new SubscriptionRepository(this);

    public IBorrowingRepository Borrowings =>
        _borrowings ??= new BorrowingRepository(this);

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
