create procedure usp_DeleteCustomers
	@CustomerID int
as
begin
	set nocount on;

	update Customers
	set IsActive = 0,
		UpdateDate = GETDATE()
	where CustomerID = @CustomerID

	return 0;
end