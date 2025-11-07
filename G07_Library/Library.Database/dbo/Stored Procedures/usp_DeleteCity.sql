create procedure usp_DeleteCity
	@CityID int
as
begin
	set nocount on;

	update Cities
	set IsActive = 0,
		UpdateDate = GETDATE()
	where CityID = @CityID

	return 0;
end