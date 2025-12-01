using Library.DTO.People;
using Library.Repositories;

namespace Library.Tests
{
    [TestFixture]
    internal class AuthorRepositoryTests
    {
        private const string ConnectionString =
        "Server=LAPTOP-4OJRG3M6\\SQLSERVER;Database=G07_Library_TEST;Integrated Security=True;TrustServerCertificate=True;";

        private AuthorRepository _repository = new(ConnectionString);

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
            AuthorDto author = new()
            {
                FirstName = "Jon",
                LastName = "Doel",
                Gender = 'M',
                BirthDate = new DateTime(1903, 6, 25),
                NationalityID = 1,
                CityID = 1
            };

            // Act
            int newAuthorId = _repository.Insert(author);
            AuthorDto? insertedAuthor = _repository.GetById(newAuthorId);

            // Assert
            Assert.That(newAuthorId, Is.GreaterThan(0));
            Assert.That(newAuthorId, Is.EqualTo(insertedAuthor!.AuthorID));
            Assert.That(insertedAuthor!.FirstName, Is.EqualTo(author.FirstName));
            Assert.That(insertedAuthor!.BirthDate, Is.EqualTo(author.BirthDate));
            Assert.That(insertedAuthor.NationalityID, Is.EqualTo(author.NationalityID));
            Assert.That(insertedAuthor.CityID, Is.EqualTo(author.CityID));
        }

        [Test]
        public void Insert_ShouldNotInsert()
        {
            ;
            AuthorDto author = new()
            {
                FirstName = null!,
                Gender = 'M',
            };
            // Act & Assert
            Assert.Throws<SqlException>(() => _repository.Insert(author));
        }

        [Test]
        public void Update_ShouldUpdate()
        {
            AuthorDto author = _repository.GetById(1)!;
            author.FirstName = "UpdatedFirstName";
            author.BirthDate = DateTime.Now;
            author.NationalityID = 2; author.CityID = 3;

            // Act
            _repository.Update(author);
            AuthorDto? updatedAuthor = _repository.GetById(1);

            // Assert
            Assert.That(updatedAuthor, Is.Not.Null);
            Assert.That(updatedAuthor!.FirstName, Is.EqualTo(author.FirstName));
            Assert.That(updatedAuthor!.BirthDate?.Date,Is.EqualTo(author.BirthDate!.Value.Date));
            Assert.That(updatedAuthor!.NationalityID, Is.EqualTo(author.NationalityID));
        }

        [Test]
        public void Update_ShouldNotUpdate()
        {
            AuthorDto author = _repository.GetById(1)!;
            author.FirstName = null!;

            // Act & Assert
            Assert.Throws<SqlException>(() => _repository.Update(author));
        }

        [Test]
        public void Delete_ShouldDelete()
        {
            // Act
            _repository.Delete(2);
            AuthorDto? deletedAuthor = _repository.GetById(2);

            // Assert
            Assert.That(deletedAuthor, Is.Null);
        }

        [Test]
        public void Delete_ShouldNoDelete_NonExistendId()
        {
            // Act & Assert
            Assert.DoesNotThrow(() => _repository.Delete(999));
        }

        [Test]
        public void GetById_ShouldReturnAuthor_WhenFound()
        {
            // Act
            AuthorDto? author = _repository.GetById(1);

            // Assert
            Assert.That(author, Is.Not.Null);
            Assert.That(author!.AuthorID, Is.EqualTo(1));
        }

        [Test]
        public void GetById_ShouldReturnNull_WhenNotFound()
        {
            // Act
            AuthorDto? author = _repository.GetById(999);

            // Assert
            Assert.That(author, Is.Null);

        }

        [Test]
        public void Search_ShouldReturnResults()
        {
            // Act
            IEnumerable<AuthorDto> authors = _repository.Search("j");

            // Assert
            Assert.That(authors, Is.Not.Empty);
            Assert.That(authors.Any(a => a.FirstName.Contains("John")));
            Assert.That(authors.Any(a => a.LastName.Contains("Johnson")));
        }

        [Test]
        public void Search_ShouldReturnEmpty_WhenNoResult()
        {
            // Act
            IEnumerable<AuthorDto> results = _repository.Search("NO_AUTHOR_LIKE_THIS");

            // Assert
            Assert.That(results, Is.Empty);
        }
    }
}