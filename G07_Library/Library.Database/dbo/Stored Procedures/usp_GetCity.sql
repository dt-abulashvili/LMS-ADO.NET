create procedure usp_GetCity
	@ID int
as
begin
	set nocount on;

	select *
	from vw_CityDetails
	where CityID = @ID;

	return 0;
end