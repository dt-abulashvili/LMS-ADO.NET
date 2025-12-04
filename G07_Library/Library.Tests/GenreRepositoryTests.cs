using Library.DTO.Books;
using Library.DTO.Shared;
using Library.Repositories;

namespace Library.Tests;

[TestFixture]
internal class GenreRepositoryTests
{
    private const string ConnectionString =
    "Server=CAI-A-1\\MSSQLSERVER03;Database=G07_LibraryTEST;Integrated Security=True;TrustServerCertificate=True;";

    private GenreRepository _repository = new(ConnectionString);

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
        GenreDto genre = new()
        {
            Name = "Scient Fiction",
            Description = "Books that explore imaginative and futuristic concepts.",
            IsForKids = false
        };
        // Act
        int newGenreId = _repository.Insert(genre);
        GenreDto? insertedGenre = _repository.GetById(newGenreId);
        // Assert
        Assert.That(newGenreId, Is.GreaterThan(0));
        Assert.That(newGenreId, Is.EqualTo(insertedGenre!.GenreID));
        Assert.That(insertedGenre, Is.Not.Null);
        Assert.That(insertedGenre.Name, Is.EqualTo(genre.Name));
        Assert.That(insertedGenre.Description, Is.EqualTo(genre.Description));
        Assert.That(insertedGenre.IsForKids, Is.EqualTo(genre.IsForKids));
        Assert.That(insertedGenre.ParentID, Is.Null);
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        GenreDto genre = new()
        {
            Name = null!,
            Description = "Books that explore imaginative and futuristic concepts.",
        };
        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Insert(genre));
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        GenreDto genre = _repository.GetById(1)!;

        genre.Name = "Updated Name";
        genre.Description = "Updated Description";

        //act
        _repository.Update(genre);
        GenreDto? updatedGenre = _repository.GetById(1);

        //assert
        Assert.That(updatedGenre, Is.Not.Null);
        Assert.That(updatedGenre!.Name, Is.EqualTo(genre.Name));
        Assert.That(updatedGenre.Description, Is.EqualTo(genre.Description));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        GenreDto genre = _repository.GetById(1)!;
        genre.Name = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(genre));
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _repository.Delete(2);
        GenreDto? deletedGenre = _repository.GetById(2);
        // Assert
        Assert.That(deletedGenre, Is.Null);
    }

    [Test]
    public void Delete_ShouldNotDelete_NonExistentId()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _repository.Delete(9999));
    }

    [Test]
    public void GetById_ShouldReturnGenre_WhenFound()
    {
        // Act
        GenreDto? genre = _repository.GetById(1);

        // Assert
        Assert.That(genre, Is.Not.Null);
        Assert.That(genre!.GenreID, Is.EqualTo(1));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {
        // Act
        GenreDto? genre = _repository.GetById(999);
        // Assert
        Assert.That(genre, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        IEnumerable<GenreDto> results = _repository.Search("F");

        // Assert
        Assert.That(results, Is.Not.Empty);
        Assert.That(results.Any(c => c.Name.Contains("Fiction")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        IEnumerable<GenreDto> results = _repository.Search("NonExistentGenre");
        Assert.That(results, Is.Empty);
    }

}
