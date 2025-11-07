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

	if @SubscriptionID is not null
	begin
		if dbo.fn_IsSubscriptionOwnedByCustomer(@SubscriptionID, @CustomerID) = 0
		begin
			raiserror('The subscription does not belong to the specified customer.', 16, 1);
			return -1;
		end
	end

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