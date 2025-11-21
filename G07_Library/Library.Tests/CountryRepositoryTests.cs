using Library.DTO.Shared;
using Library.Repositories;
using Microsoft.Data.SqlClient;

namespace Library.Tests
{
    public class CountryRepositoryTests
    {
        private const string ConnectionString = "Server=.;Database=G07_Library_DEV;Integrated Security=True;TrustServerCertificate=True;";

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
    }
}