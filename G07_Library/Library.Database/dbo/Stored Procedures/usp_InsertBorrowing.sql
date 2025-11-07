create procedure usp_InsertBorrowing
	@CustomerID int,
	@SubscriptionID int = null,
	@BorrowDate date,
	@DueDate date,
	@ReturnDate date = null,
	@BorrowingID int output
as
begin
	set nocount on;

	insert into Borrowings (CustomerID, SubscriptionID, BorrowDate, DueDate, ReturnDate)
	values (@CustomerID, @SubscriptionID, @BorrowDate, @DueDate, @ReturnDate)
	
	set @BorrowingID = SCOPE_IDENTITY();
	
	return 0;
end