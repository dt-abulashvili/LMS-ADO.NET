using Library.DTO.Shared;
using Library.Repositories;
using Microsoft.Data.SqlClient;

namespace Library.Tests
{
    [TestFixture]
    public class CountryRepositoryTests
    {
        private const string ConnectionString =
            "Server=.;Database=G07_Library_DEV;Integrated Security=True;TrustServerCertificate=True;";

        private CountryRepository _repository = new(ConnectionString);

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
            CountryRepository repository = new(ConnectionString);
            CountryDto country = repository.GetById(2)!;
            country.Name = null!;

            // Act & Assert
            Assert.Throws<SqlException>(() => repository.Update(country));
        }

        [Test]
        public void Delete_ShouldDelete()
        {
            CountryRepository repository = new(ConnectionString);

            // Act
            repository.Delete(3);
            CountryDto? deletedCountry = repository.GetById(3);

            // Assert
            Assert.That(deletedCountry, Is.Null);
        }

        [Test]
        public void Delete_ShouldNotDelete_NonExistentId()
        {
            CountryRepository repository = new(ConnectionString);

            // Act & Assert
            Assert.DoesNotThrow(() => repository.Delete(999));
        }

        [Test]
        public void GetById_ShouldReturnCountry_WhenFound()
        {
            CountryRepository repository = new(ConnectionString);

            // Act
            CountryDto? country = repository.GetById(1);

            // Assert
            Assert.That(country, Is.Not.Null);
            Assert.That(country!.Name, Is.EqualTo("USA"));
        }

        [Test]
        public void GetById_ShouldReturnNull_WhenNotFound()
        {
            CountryRepository repository = new(ConnectionString);

            // Act
            CountryDto? country = repository.GetById(999);

            // Assert
            Assert.That(country, Is.Null);
        }

        [Test]
        public void Search_ShouldReturnResults()
        {
            CountryRepository repository = new(ConnectionString);

            // Act
            IEnumerable<CountryDto> results = repository.Search("Azer");

            // Assert
            Assert.That(results, Is.Not.Empty);
            Assert.That(results.Any(c => c.Name.Contains("Azerbaijan")));
            Assert.That(results.Any(c => c.Description.Contains("Country in the Caucasus")));
        }

        [Test]
        public void Search_ShouldReturnEmpty_WhenNoResults()
        {
            CountryRepository repository = new(ConnectionString);

            // Act
            IEnumerable<CountryDto> results = repository.Search("NonExistentCountry");

            // Assert
            Assert.That(results, Is.Empty);
        }
    }
}