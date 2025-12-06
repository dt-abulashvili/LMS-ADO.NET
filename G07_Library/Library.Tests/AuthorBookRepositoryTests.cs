using Library.DTO.People;
using Library.Repositories;

namespace Library.Tests;

[TestFixture]
internal class AuthorBookRepositoryTests : ConfigurationManager
{
    private AuthorBookRepository _repository;

    [SetUp]
    public void Setup()
    {
        _repository = new AuthorBookRepository(ConnectionString);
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
    public void AssignAuthorToBook_ShouldAssign()
    {
        // Act
        _repository.AssignAuthorToBook(4, 4);

        // Assert
        IEnumerable<AuthorDto> authors = _repository.GetAuthorsForBook(4);
        Assert.That(authors.Any(a => a.AuthorID == 4));
    }

    [Test]
    public void AssignAuthorToBook_ShouldThrow_WhenAlreadyAssigned()
    {
        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.AssignAuthorToBook(1, 1));
    }

    [Test]
    public void UnassignAuthorFromBook_ShouldUnassign()
    {
        // Act
        _repository.UnassignAuthorFromBook(1, 1);

        // Assert
        IEnumerable<AuthorDto> authors = _repository.GetAuthorsForBook(1);
        Assert.That(authors.All(a => a.AuthorID != 1));
    }

    [Test]
    public void UnassignAuthorFromBook_ShouldThrow_WhenNotAssigned()
    {
        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.UnassignAuthorFromBook(9999, 9999));
    }

    [Test]
    public void GetAuthorsForBook_ShouldReturnAuthors()
    {
        // Act
        IEnumerable<AuthorDto> authors = _repository.GetAuthorsForBook(1);

        // Assert
        Assert.That(authors, Is.Not.Empty);
        Assert.That(authors.Any(a => a.AuthorID == 1));
    }

    [Test]
    public void GetAuthorsForBook_ShouldReturnEmpty_WhenNoneExist()
    {
        // Act
        IEnumerable<AuthorDto> authors = _repository.GetAuthorsForBook(9999);

        // Assert
        Assert.That(authors, Is.Empty);
    }
}
