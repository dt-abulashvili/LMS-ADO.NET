create procedure usp_GetCountry
	@ID int
as
begin
	set nocount on;

	select *
	from vw_CountryDetails
	where CountryID = @ID;

	return 0;
end