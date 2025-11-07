create procedure usp_DeleteBorrowing
	@BorrowingID int
as
begin
	set nocount on;

	update Borrowings
	set IsCancelled = 1,
		UpdateDate = GETDATE()
	where BorrowingID = @BorrowingID

	return 0;
end