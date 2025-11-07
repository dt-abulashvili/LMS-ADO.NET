create procedure usp_UpdateCustomers
	@CustomerID int,
	@FirstName nvarchar(50),
	@LastName nvarchar(50),
	@Email varchar(50),
	@Phone varchar(50),
	@PIN varchar(15),
	@AddressLine1 nvarchar(150),
	@AddressLine2 nvarchar(150) = null,
	@ZipCode varchar(20) = null,
	@CityID int = null
as
begin
	set nocount on;

	update Customers
	set FirstName = @FirstName,
		LastName = @LastName,
		Email = @Email,
		Phone = @Phone,
		PIN = @PIN,
		AddressLine1 = @AddressLine1,
		AddressLine2 = @AddressLine2,
		ZipCode = @ZipCode,
		CityID = @CityID,
		UpdateDate = GETDATE()
	where CustomerID = @CustomerID

	return 0;
end