using Library.DTO.Books;
using Library.Repositories;

namespace Library.Tests;

[TestFixture]
internal class GenreBookRepositoryTests : ConfigurationManager
{
    private GenreBookRepository _repository;

    [SetUp]
    public void Setup()
    {
        _repository = new GenreBookRepository(ConnectionString);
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

    [Test]
    public void AssignGenreToBook_ShouldAssign()
    {
        // Act
        _repository.AssignGenreToBook(4, 1);
        _repository.AssignGenreToBook(4, 2);

        // Assert
        IEnumerable<GenreDto> genres = _repository.GetGenresForBook(4);
        Assert.That(genres.Any(g => g.GenreID == 1));
        Assert.That(genres.Any(g => g.GenreID == 2));
    }

    [Test]
    public void AssignGenreToBook_ShouldThrow_WhenAlreadyAssigned()
    {
        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.AssignGenreToBook(3, 1));
    }

    [Test]
    public void UnassignGenreFromBook_ShouldUnassign()
    {
        // Act
        _repository.UnassignGenreFromBook(3, 1);

        // Assert
        IEnumerable<GenreDto> genres = _repository.GetGenresForBook(1);
        Assert.That(genres.All(g => g.GenreID != 1));
    }

    [Test]
    public void UnassignGenreFromBook_ShouldThrow_WhenNotAssigned()
    {
        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.UnassignGenreFromBook(9999, 9999));
    }

    [Test]
    public void GetGenresForBook_ShouldReturnGenres()
    {
        // Act
        IEnumerable<GenreDto> genres = _repository.GetGenresForBook(4);

        // Assert
        Assert.That(genres, Is.Not.Empty);
        Assert.That(genres.Any(g => g.GenreID == 2));
        Assert.That(genres.Any(g => g.GenreID == 1));
    }

    [Test]
    public void GetGenresForBook_ShouldReturnEmpty_WhenNoneExist()
    {
        // Act
        IEnumerable<GenreDto> genres = _repository.GetGenresForBook(9999);

        // Assert
        Assert.That(genres, Is.Empty);
    }
}
