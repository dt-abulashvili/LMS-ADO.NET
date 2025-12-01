using Library.DTO.People;
using Library.DTO.Shared;
using Library.Repositories;

namespace Library.Tests;

[TestFixture]
internal class CustomerRepositoryTests
{
    private const string ConnectionString =
    "Server=LAPTOP-4OJRG3M6\\SQLSERVER;Database=G07_Library_TEST;Integrated Security=True;TrustServerCertificate=True;";

    private CustomerRepository _repository = new(ConnectionString);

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

    [Test]
    public void Insert_ShouldInsert()
    {
        CustomerDto customer = new()
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "JohnDoe@gmail.com",
            PIN = "5838252934",
            CityID = 1
        };

        // Act
        int newCustomerId = _repository.Insert(customer);
        CustomerDto? insertedCustomer = _repository.GetById(newCustomerId);

        // Assert
        Assert.That(newCustomerId, Is.GreaterThan(0));
        Assert.That(newCustomerId, Is.EqualTo(insertedCustomer!.CustomerID));
        Assert.That(insertedCustomer!.FirstName, Is.EqualTo(customer.FirstName));
        Assert.That(insertedCustomer.Email, Is.EqualTo(customer.Email));
        Assert.That(insertedCustomer.CityID, Is.EqualTo(customer.CityID));
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        CustomerDto customer = new()
        {
            FirstName = null!,
            LastName = "Doe",
        };

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Insert(customer));
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        CustomerDto customer = _repository.GetById(1)!;
        customer.FirstName = "Updated Customer Name";
        customer.Email = "updatedemail@gmail.com";
        customer.CityID = 2;

        // Act
        _repository.Update(customer);
        CustomerDto? updatedCustomer = _repository.GetById(1);

        //Assert
        Assert.That(updatedCustomer, Is.Not.Null);
        Assert.That(updatedCustomer!.FirstName, Is.EqualTo(customer.FirstName));
        Assert.That(updatedCustomer!.Email, Is.EqualTo(customer.Email));
        Assert.That(updatedCustomer!.CityID, Is.EqualTo(customer.CityID));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        CustomerDto customer = _repository.GetById(1)!;
        customer.FirstName = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(customer));
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _repository.Delete(2);
        CustomerDto? deletedCustomer = _repository.GetById(2);

        // Assert
        Assert.That(deletedCustomer, Is.Null);
    }

    [Test]
    public void Delete_ShouldNotDelete_NonExistentId()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _repository.Delete(9999));
    }

    [Test]
    public void GetById_ShouldReturnCustomer_WhenFound()
    {
        // Act
        CustomerDto? customer = _repository.GetById(1);

        // Assert
        Assert.That(customer, Is.Not.Null);
        Assert.That(customer!.PIN, Is.EqualTo("452100"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {

        // Act
        CustomerDto? customer = _repository.GetById(999);

        // Assert
        Assert.That(customer, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        IEnumerable<CustomerDto> results = _repository.Search("a");

        // Assert
        Assert.That(results, Is.Not.Empty);
        Assert.That(results.Any(c => c.FirstName.Contains("Anna")));
        Assert.That(results.Any(c => c.FirstName.Contains("Leila")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        // Act
        IEnumerable<CustomerDto> results = _repository.Search("NonExistentCustomer");

        // Assert
        Assert.That(results, Is.Empty);
    }
}