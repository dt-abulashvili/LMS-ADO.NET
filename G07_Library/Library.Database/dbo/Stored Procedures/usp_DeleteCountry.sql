create procedure usp_DeleteCountry
	@CountryID int
as
begin
	set nocount on;

	update Countries
	set IsActive = 0,
		UpdateDate = GETDATE()
	where CountryID = @CountryID

	return 0;
end