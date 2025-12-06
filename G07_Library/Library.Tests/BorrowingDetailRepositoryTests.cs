using Library.DTO.Borrowing;
using Library.DTO.Books;
using Library.Repositories;

namespace Library.Tests;

[TestFixture]
internal class BorrowingDetailRepositoryTests : ConfigurationManager
{
    private BorrowingDetailRepository _repository;

    [SetUp]
    public void Setup()
    {
        _repository = new BorrowingDetailRepository(ConnectionString);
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
    public void Get_ShouldReturnDetail_WhenFound()
    {
        // Act
        BorrowingDetailDto? detail = _repository.Get(1, 1);

        // Assert
        Assert.That(detail, Is.Not.Null);
        Assert.That(detail!.BookID, Is.EqualTo(1));
        Assert.That(detail.BorrowingID, Is.EqualTo(1));
    }

    [Test]
    public void Get_ShouldReturnNull_WhenNotFound()
    {
        // Act
        BorrowingDetailDto? detail = _repository.Get(9999, 9999);

        // Assert
        Assert.That(detail, Is.Null);
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        BorrowingDetailDto dto = new()
        {
            BookID = 2,
            BorrowingID = 1,
            Quantity = 1,
            UnitPrice = 0
        };

        // Act
        _repository.Insert(dto);
        BorrowingDetailDto? inserted = _repository.Get(dto.BookID, dto.BorrowingID);

        // Assert
        Assert.That(inserted, Is.Not.Null);
        Assert.That(inserted!.Quantity, Is.EqualTo(dto.Quantity));
        Assert.That(inserted.UnitPrice, Is.EqualTo(dto.UnitPrice));
    }

    [Test]
    public void Insert_ShouldNotInsert_InvalidPrice()
    {
        BorrowingDetailDto dto = new()
        {
            BookID = 3,
            BorrowingID = 1,
            Quantity = 1,
            UnitPrice = -5 // invalid
        };

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Insert(dto));
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        BorrowingDetailDto dto = _repository.Get(1, 1)!;
        dto.Quantity = 5;

        // Act
        _repository.Update(dto);
        BorrowingDetailDto? updated = _repository.Get(1, 1);

        // Assert
        Assert.That(updated, Is.Not.Null);
        Assert.That(updated!.Quantity, Is.EqualTo(dto.Quantity));
    }

    [Test]
    public void Update_ShouldNotUpdate_WhenInvalidData()
    {
        BorrowingDetailDto dto = _repository.Get(1, 1)!;
        dto.UnitPrice = -100;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(dto));
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _repository.Delete(2, 2); // known seeded detail
        BorrowingDetailDto? deleted = _repository.Get(2, 2);

        // Assert
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public void Delete_ShouldNotThrow_WhenNotExisting()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _repository.Delete(9999, 9999));
    }

    [Test]
    public void GetBooksForBorrowing_ShouldReturnBooks()
    {
        // Act
        IEnumerable<BookDto> books = _repository.GetBooksForBorrowing(1);

        // Assert
        Assert.That(books, Is.Not.Empty);
        Assert.That(books.Any(b => b.BookID == 1));
    }

    [Test]
    public void GetBooksForBorrowing_ShouldReturnEmpty_WhenNoneExist()
    {
        // Act
        IEnumerable<BookDto> books = _repository.GetBooksForBorrowing(9999);

        // Assert
        Assert.That(books, Is.Empty);
    }
}
