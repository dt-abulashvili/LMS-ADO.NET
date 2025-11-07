create procedure usp_InsertBorrowingDetail
	@BookID int,
	@BorrowingID int,
	@Quantity int,
	@UnitPrice money,
	@IsIncludedInSubscription bit = 0
as
begin
	set nocount on;

	insert into BorrowingsDetails (BookID, BorrowingID, Quantity, UnitPrice, IsIncludedInSubscription)
	values (@BookID, @BorrowingID, @Quantity, @UnitPrice, @IsIncludedInSubscription)
	
	return 0;
end