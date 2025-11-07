create procedure usp_UpdateBorrowingDetail
	@BookID int,
	@BorrowingID int,
	@Quantity int,
	@UnitPrice money,
	@IsIncludedInSubscription bit = 0
as
begin
	set nocount on;

	update BorrowingsDetails
	set Quantity = @Quantity,
		UnitPrice = @UnitPrice,
		IsIncludedInSubscription = @IsIncludedInSubscription
	where BookID = @BookID and BorrowingID = @BorrowingID

	return 0;
end