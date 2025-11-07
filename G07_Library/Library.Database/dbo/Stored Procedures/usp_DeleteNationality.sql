create procedure usp_DeleteNationality
	@NationalityID int
as
begin
	set nocount on;

	update Nationalities
	set IsActive = 0,
		UpdateDate = GETDATE()
	where NationalityID = @NationalityID

	return 0;
end