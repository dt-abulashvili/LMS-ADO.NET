using Library.DTO.Shared;
using Library.Repositories;
using Library.Repositories.Interfaces;

namespace Library.Tests;

[TestFixture]
internal class CountryRepositoryTests : RepositoryTestBase
{
    private ICountryRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.CountryRepository;
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        CountryDto country = new()
        {
            Name = "Georgia",
            Description = "Country in the Caucasus region"
        };

        // Act
        int newCountryId = _repository.Insert(country);
        CountryDto? insertedCountry = _repository.GetById(newCountryId);

        // Assert
        Assert.That(newCountryId, Is.GreaterThan(0));
        Assert.That(newCountryId, Is.EqualTo(insertedCountry!.CountryID));
        Assert.That(insertedCountry, Is.Not.Null);
        Assert.That(insertedCountry!.Name, Is.EqualTo(country.Name));
        Assert.That(insertedCountry.Description, Is.EqualTo(country.Description));
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        CountryDto country = new()
        {
            Name = null!,
            Description = "Country in the Caucasus region"
        };

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Insert(country));
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        CountryDto country = _repository.GetById(1)!;
        country.Name = $"{country.Name} Updated";
        country.Description = "Updated Description";

        // Act
        _repository.Update(country);
        CountryDto? updatedCountry = _repository.GetById(1);

        // Assert
        Assert.That(updatedCountry, Is.Not.Null);
        Assert.That(updatedCountry!.Name, Is.EqualTo(country.Name));
        Assert.That(updatedCountry.Description, Is.EqualTo(country.Description));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        CountryDto country = _repository.GetById(1)!;
        country.Name = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(country));
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _repository.Delete(2);
        CountryDto? deletedCountry = _repository.GetById(2);

        // Assert
        Assert.That(deletedCountry, Is.Null);
    }

    [Test]
    public void GetById_ShouldReturnCountry_WhenFound()
    {
        // Act
        CountryDto? country = _repository.GetById(3);

        //todo: This condition will not work after update.
        // Assert
        Assert.That(country, Is.Not.Null);
        Assert.That(country!.Name, Is.EqualTo("Armenia"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {
        // Act
        CountryDto? country = _repository.GetById(999);

        // Assert
        Assert.That(country, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        IEnumerable<CountryDto> results = _repository.Search("a").ToList();

        // Assert
        Assert.That(results, Is.Not.Empty);
        Assert.That(results.Any(c => c.Name.Contains("Azerbaijan")));
        Assert.That(results.Any(c => c.Name.Contains("Canada")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        // Act
        IEnumerable<CountryDto> results = _repository.Search("NonExistentCountry");

        // Assert
        Assert.That(results, Is.Empty);
    }

    [Test]
    public void Transaction_ShouldCommit()
    {
        // Arrange
        CountryDto country = new()
        {
            Name = "TestCommitCountry",
            Description = "Should be committed"
        };

        int id = _repository.Insert(country);

        // Act
        _unitOfWork.CommitTransaction();
        _unitOfWork.Dispose();

        // Assert (new UnitOfWork & connection)
        using SqlConnection newConnection = new(ConfigurationManager.ConnectionString);
        using UnitOfWork newUow = new(newConnection);
        newUow.OpenConnection();

        CountryDto? committedCountry =
            newUow.CountryRepository.GetById(id);

        Assert.That(committedCountry, Is.Not.Null);
        Assert.That(committedCountry!.Name, Is.EqualTo("TestCommitCountry"));
    }

    [Test]
    public void Transaction_ShouldRollback()
    {
        // Arrange
        CountryDto country = new()
        {
            Name = "TestRollbackCountry",
            Description = "Should NOT be saved"
        };

        int id = _repository.Insert(country);

        // Act
        _unitOfWork.RollbackTransaction();
        _unitOfWork.Dispose();

        // Assert (new UnitOfWork & connection)
        using SqlConnection newConnection = new(ConfigurationManager.ConnectionString);
        using UnitOfWork newUow = new(newConnection);
        newUow.OpenConnection();

        CountryDto? rolledBackCountry =
            newUow.CountryRepository.GetById(id);

        Assert.That(rolledBackCountry, Is.Null);
    }
}