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

	if @SubscriptionID is not null
	begin
		if dbo.fn_IsSubscriptionOwnedByCustomer(@SubscriptionID, @CustomerID) = 0
		begin
			raiserror('The subscription does not belong to the specified customer.', 16, 1);
			return -1;
		end
	end

	insert into Borrowings (CustomerID, SubscriptionID, BorrowDate, DueDate, ReturnDate)
	values (@CustomerID, @SubscriptionID, @BorrowDate, @DueDate, @ReturnDate)
	
	set @BorrowingID = SCOPE_IDENTITY();
	
	return 0;
end