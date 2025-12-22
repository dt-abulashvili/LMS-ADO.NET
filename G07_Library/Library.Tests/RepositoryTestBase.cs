using Library.Repositories;

namespace Library.Tests;

internal abstract class RepositoryTestBase
{
    protected UnitOfWork _unitOfWork;

    [SetUp]
    public void Setup()
    {
        _unitOfWork = new UnitOfWork(new SqlConnection(ConfigurationManager.ConnectionString));

        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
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