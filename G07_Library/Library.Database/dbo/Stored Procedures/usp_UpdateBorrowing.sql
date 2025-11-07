create procedure usp_UpdateBorrowing
	@BorrowingID int,
	@CustomerID int,
	@SubscriptionID int = null,
	@BorrowDate date,
	@DueDate date,
	@ReturnDate date = null
as
begin
	set nocount on;

	update Borrowings
	set CustomerID = @CustomerID,
		SubscriptionID = @SubscriptionID,
		BorrowDate = @BorrowDate,
		DueDate = @DueDate,
		ReturnDate = @ReturnDate,
		UpdateDate = GETDATE()
	where BorrowingID = @BorrowingID

	return 0;
end