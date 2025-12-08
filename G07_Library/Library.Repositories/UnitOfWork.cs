using Library.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SqlConnection _connection;
    private SqlTransaction? _transaction;

    private IAuthorRepository? _authorRepository;
    private readonly Lazy<IBookRepository> _bookRepository;
    private GenreRepository? _genres;
    private CustomerRepository? _customers;
    private CityRepository? _cities;
    private CountryRepository? _countries;
    private NationalityRepository? _nationalities;
    private PublisherRepository? _publishers;
    private SubscriptionRepository? _subscriptions;
    private BorrowingRepository? _borrowings;

    public UnitOfWork(SqlConnection connection)
    {
        _connection = connection;
        _bookRepository = new Lazy<IBookRepository>(() => new BookRepository(_connection));
    }

    public IAuthorRepository AuthorRepository =>
        _authorRepository ??= new AuthorRepository(_connection);

    public IBookRepository BookRepository => _bookRepository.Value;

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

    public void OpenConnection()
    {
        if (_connection.State != ConnectionState.Open)
            _connection.Open();
    }

    public void CloseConnection()
    {
        if (_connection.State != ConnectionState.Closed)
            _connection.Close();
    }

    public void BeginTransaction()
    {
        _transaction = _connection.BeginTransaction();
    }

    public void CommitTransaction()
    {
        _transaction?.Commit();
        _transaction = null;
    }

    public void RollbackTransaction()
    {
        _transaction?.Rollback();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        if (_connection.State != ConnectionState.Closed)
            _connection.Close();
        _connection.Dispose();
    }
}
