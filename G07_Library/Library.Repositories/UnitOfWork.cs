using Library.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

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
        _connection = connection;

        _authorRepository = new Lazy<IAuthorRepository>(() => new AuthorRepository(_connection));
        _bookRepository = new Lazy<IBookRepository>(() => new BookRepository(_connection));
        _genreRepository = new Lazy<IGenreRepository>(() => new GenreRepository(_connection));
        _customerRepository = new Lazy<ICustomerRepository>(() => new CustomerRepository(_connection));
        _cityRepository = new Lazy<ICityRepository>(() => new CityRepository(_connection));
        _countryRepository = new Lazy<ICountryRepository>(() => new CountryRepository(_connection));
        _nationalityRepository = new Lazy<INationalityRepository>(() => new NationalityRepository(_connection));
        _publisherRepository = new Lazy<IPublisherRepository>(() => new PublisherRepository(_connection));
        _subscriptionRepository = new Lazy<ISubscriptionRepository>(() => new SubscriptionRepository(_connection));
        _borrowingRepository = new Lazy<IBorrowingRepository>(() => new BorrowingRepository(_connection));
    }

    //using Activator to create repositories

    //public UnitOfWork(SqlConnection connection)
    //{
    //    _connection = connection;

    //    _authorRepository = CreateRepository<IAuthorRepository, AuthorRepository>();
    //    _bookRepository = CreateRepository<IBookRepository, BookRepository>();
    //    _genreRepository = CreateRepository<IGenreRepository, GenreRepository>();
    //    _customerRepository = CreateRepository<ICustomerRepository, CustomerRepository>();
    //    _cityRepository = CreateRepository<ICityRepository, CityRepository>();
    //    _countryRepository = CreateRepository<ICountryRepository, CountryRepository>();
    //    _nationalityRepository = CreateRepository<INationalityRepository, NationalityRepository>();
    //    _publisherRepository = CreateRepository<IPublisherRepository, PublisherRepository>();
    //    _subscriptionRepository = CreateRepository<ISubscriptionRepository, SubscriptionRepository>();
    //    _borrowingRepository = CreateRepository<IBorrowingRepository, BorrowingRepository>();
    //}

    //private Lazy<TInterface> CreateRepository<TInterface, TImplementation>()
    //    where TImplementation : class, TInterface
    //{
    //    return new Lazy<TInterface>(() =>
    //        (TInterface)Activator.CreateInstance(typeof(TImplementation), _connection)!);
    //}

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
