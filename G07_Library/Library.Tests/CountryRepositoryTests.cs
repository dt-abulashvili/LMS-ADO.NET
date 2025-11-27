using Library.DTO.Shared;
using Library.Repositories;
using Microsoft.Data.SqlClient;

namespace Library.Tests
{
    [TestFixture]
    public class CountryRepositoryTests
    {
        private const string ConnectionString =
            "Server=LAPTOP-4OJRG3M6\\SQLSERVER;Database=G07_Library_TEST;Integrated Security=True;TrustServerCertificate=True;";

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
            CountryRepository repository = new(ConnectionString);
            CountryDto country = new()
            {
                Name = "Georgia",
                Description = "Country in the Caucasus region"
            };

            // Act
            int newCountryId = repository.Insert(country);
            CountryDto? insertedCountry = repository.GetById(newCountryId);

            // Assert
            Assert.That(newCountryId, Is.GreaterThan(0));
            Assert.That(insertedCountry, Is.Not.Null);
            Assert.That(insertedCountry!.Name, Is.EqualTo(country.Name));
            Assert.That(insertedCountry.Description, Is.EqualTo(country.Description));
        }

        [Test]
        public void Insert_ShouldNotInsert()
        {
            CountryRepository repository = new(ConnectionString);
            CountryDto country = new()
            {
                Name = null!,
                Description = "Country in the Caucasus region"
            };

            // Act & Assert
            Assert.Throws<SqlException>(() => repository.Insert(country));
        }

        [Test]
        public void Update_ShouldUpdate()
        {
            CountryRepository repository = new(ConnectionString);
            CountryDto country = repository.GetById(1)!;
            country.Name = $"{country.Name} Updated";
            country.Description = "Updated Description";

            // Act
            repository.Update(country);
            CountryDto? updatedCountry = repository.GetById(1);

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
    }
}