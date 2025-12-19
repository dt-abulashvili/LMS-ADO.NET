using Library.Repositories;

namespace Library.Tests;

internal abstract class RepositoryTestBase
{
    protected readonly UnitOfWork _unitOfWork;

    public RepositoryTestBase()
    {
        _unitOfWork = new UnitOfWork(new SqlConnection(ConfigurationManager.ConnectionString));
    }

    [SetUp]
    public void Setup()
    {
        _unitOfWork.OpenConnection();
    }

    [TearDown]
    public void TearDown()
    {
        _unitOfWork.Dispose();
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        DatabaseHelper.ClearDatabase();
        DatabaseHelper.SeedDatabase();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        DatabaseHelper.ClearDatabase();
    }
}