using Library.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Library.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SqlConnection _connection;
    private SqlTransaction? _transaction;

    private readonly Dictionary<Type, Lazy<object>> _repos = new();

    public UnitOfWork(SqlConnection connection)
    {
        _connection = connection;
    }

    public TRepository GetRepository<TRepository, TImplementation>()
        where TImplementation : TRepository
    {
        if (!_repos.ContainsKey(typeof(TRepository)))
        {
            _repos[typeof(TRepository)] = new Lazy<object>(() => Activator.CreateInstance(typeof(TImplementation),_connection)!);
        }

        return (TRepository)_repos[typeof(TRepository)].Value;
    }

    public IAuthorRepository AuthorRepository => GetRepository<IAuthorRepository, AuthorRepository>();

    public IBookRepository BookRepository => GetRepository<IBookRepository, BookRepository>();

    public IGenreRepository GenreRepository => GetRepository<IGenreRepository, GenreRepository>();

    public ICustomerRepository CustomerRepository => GetRepository<ICustomerRepository, CustomerRepository>();

    public ICityRepository CityRepository => GetRepository<ICityRepository, CityRepository>();

    public ICountryRepository CountryRepository => GetRepository<ICountryRepository, CountryRepository>();

    public INationalityRepository NationalityRepository => GetRepository<INationalityRepository, NationalityRepository>();

    public IPublisherRepository PublisherRepository => GetRepository<IPublisherRepository, PublisherRepository>();

    public ISubscriptionRepository SubscriptionRepository => GetRepository<ISubscriptionRepository, SubscriptionRepository>();

    public IBorrowingRepository BorrowingRepository => GetRepository<IBorrowingRepository, BorrowingRepository>();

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
