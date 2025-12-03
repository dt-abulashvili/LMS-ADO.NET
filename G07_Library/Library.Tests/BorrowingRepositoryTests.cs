using Library.DTO.Borrowing;
using Library.Repositories;

namespace Library.Tests
{
	[TestFixture]
	internal class BorrowingRepositoryTests
	{
		private const string ConnectionString =
		"Server=BERO010\\MSSQLSERVER01;Database=G07_Library_TEST;Integrated Security=True;TrustServerCertificate=True;";

		private BorrowingRepository _repository = new(ConnectionString);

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
			BorrowingDto borrowing = new()
			{
				BorrowingId = 0,
				CustomerId = 1,
				SubscriptionID = 1,
				BorrowedDate = DateTime.Now,
				DueDate = DateTime.Now.AddDays(14),
				ReturnedDate = null
			};

			//Act
			int newBorrowingId = _repository.Insert(borrowing);
			var insertedBorrowing = _repository.GetById(newBorrowingId);

			//Assert
			Assert.That(newBorrowingId, Is.GreaterThan(0));
			Assert.That(insertedBorrowing!.BorrowingId, Is.EqualTo(newBorrowingId));
			Assert.That(insertedBorrowing.CustomerId, Is.EqualTo(borrowing.CustomerId));
			Assert.That(insertedBorrowing.SubscriptionID, Is.EqualTo(borrowing.SubscriptionID));
			Assert.That(insertedBorrowing.BorrowedDate.Date, Is.EqualTo(borrowing.BorrowedDate.Date));
			Assert.That(insertedBorrowing.DueDate.Date, Is.EqualTo(borrowing.DueDate.Date));
			Assert.That(insertedBorrowing.ReturnedDate, Is.Null);
		}


		[Test]
		public void Insert_ShouldNotInsert()
		{
			DTO.Borrowing.BorrowingDto borrowing = new()
			{
				CustomerId = 0,
			};

			// Act & Assert
			Assert.Throws<SqlException>(() => _repository.Insert(borrowing));
		}

		public BorrowingRepository Get_repository()
		{
			return _repository;
		}

		[Test]
		public void Update_ShouldUpdate(BorrowingRepository _repository)
		{
			BorrowingDto Borrowing = _repository.GetById(1)!;
			Borrowing.BorrowingId = 5;
			Borrowing.SubscriptionID = 9;


			// Act
			_repository.Update(book);
			DTO.Books.BorrowingDto? updatedBorrowing = _repository.GetById(1);

			// Assert

			//added assert for comment
			Assert.That(updatedBorrowing, Is.Not.Null);
			Assert.That(updatedBorrowing!.BorrowingId, Is.EqualTo(borrowing.BorrowingId));
			Assert.That(updatedBorrowing!.SubscriptionID, Is.EqualTo(borrowing.SubscriptionID));

		}


		[Test]
		public void Update_ShouldNotUpdate()
		{
			BorrowingDto Borrowing = _repository.GetById(1)!;
			borrowing.BorrowingId = null!;

			// Act & Assert
			Assert.Throws<SqlException>(() => _repository.Update(borrowing));
		}

		[Test]
		public void Delete_ShouldDelete()
		{
			// Act
			_repository.Delete(2);
			BorrowingDto? deletedBorrowing = _repository.GetById(2);

			// Assert
			Assert.That(deletedBorrowing, Is.Null);
		}

		[Test]
		public void Delete_ShouldNotDelete_NonExistentId()
		{
			// Act & Assert
			Assert.DoesNotThrow(() => _repository.Delete(7890));
		}

		[Test]
		public void GetById_ShouldReturnBorrowing_WhenFound()
		{
			// Act
			BorrowingDto? borrowing = _repository.GetById(1);

			// Assert
			Assert.That(borrowing, Is.Not.Null);
			Assert.That(borrowing.Title, Is.EqualTo("The Great Adventure"));
		}

		[Test]
		public void GetById_ShouldReturnNull_WhenNotFound()
		{
			// Act
			BorrowingDto? borrowing = _repository.GetById(9999);

			// Assert
			Assert.That(borrowing, Is.Null);
		}

				[Test]
		public void GetAll_ShouldReturnAllBorrowings()
		{
			// Act
			var borrowings = _repository.GetAll();

			// Assert
			Assert.That(borrowings, Is.Not.Null);
			Assert.That(borrowings.Count, Is.GreaterThanOrEqualTo(3));
		}
	}

}
