using System.Data;
using Microsoft.Data.SqlClient;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SqlConnection _connection;
    private SqlTransaction? _transaction;

    private readonly Lazy<IAuthorRepository> _authorRepository;
    private readonly Lazy<IBookRepository> _bookRepository;
    private readonly Lazy<IGenreRepository> _genreRepository;
    private readonly Lazy<ICustomerRepository> _customerRepository;
    private readonly Lazy<ICityRepository> _cityRepository;
    private readonly Lazy<ICountryRepository> _countryRepository;
    private readonly Lazy<INationalityRepository> _nationalityRepository;
    private readonly Lazy<IPublisherRepository> _publisherRepository;
    private readonly Lazy<ISubscriptionRepository> _subscriptionRepository;
    private readonly Lazy<IBorrowingRepository> _borrowingRepository;

    public UnitOfWork(SqlConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection, nameof(connection));
        _connection = connection;

        _authorRepository = new Lazy<IAuthorRepository>(() => new AuthorRepository(_connection, () => _transaction));
        _bookRepository = new Lazy<IBookRepository>(() => new BookRepository(_connection, () => _transaction));
        _genreRepository = new Lazy<IGenreRepository>(() => new GenreRepository(_connection, () => _transaction));
        _customerRepository = new Lazy<ICustomerRepository>(() => new CustomerRepository(_connection, () => _transaction));
        _cityRepository = new Lazy<ICityRepository>(() => new CityRepository(_connection, () => _transaction));
        _countryRepository = new Lazy<ICountryRepository>(() => new CountryRepository(_connection, () => _transaction));
        _nationalityRepository = new Lazy<INationalityRepository>(() => new NationalityRepository(_connection, () => _transaction));
        _publisherRepository = new Lazy<IPublisherRepository>(() => new PublisherRepository(_connection, () => _transaction));
        _subscriptionRepository = new Lazy<ISubscriptionRepository>(() => new SubscriptionRepository(_connection, () => _transaction));
        _borrowingRepository = new Lazy<IBorrowingRepository>(() => new BorrowingRepository(_connection, () => _transaction));
    }

    public IAuthorRepository AuthorRepository => _authorRepository.Value;
    public IBookRepository BookRepository => _bookRepository.Value;
    public IGenreRepository GenreRepository => _genreRepository.Value;
    public ICustomerRepository CustomerRepository => _customerRepository.Value;
    public ICityRepository CityRepository => _cityRepository.Value;
    public ICountryRepository CountryRepository => _countryRepository.Value;
    public INationalityRepository NationalityRepository => _nationalityRepository.Value;
    public IPublisherRepository PublisherRepository => _publisherRepository.Value;
    public ISubscriptionRepository SubscriptionRepository => _subscriptionRepository.Value;
    public IBorrowingRepository BorrowingRepository => _borrowingRepository.Value;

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
        if (_transaction != null)
            throw new InvalidOperationException("A transaction is already in progress.");
        _transaction = _connection.BeginTransaction();
    }

    public void CommitTransaction() 
        => TransactionHandler(() => _transaction?.Commit());

    public void RollbackTransaction() 
        => TransactionHandler(() => _transaction?.Rollback());

    //todo: Review dispose pattern
    public void Dispose()
    {
        _transaction?.Dispose();
        CloseConnection();
        _connection.Dispose();
    }

    private void TransactionHandler(Action action)
    {
        if (_transaction == null)
            throw new InvalidOperationException("No transaction in progress.");
        action();
        _transaction.Dispose();
        _transaction = null;
    }
}
