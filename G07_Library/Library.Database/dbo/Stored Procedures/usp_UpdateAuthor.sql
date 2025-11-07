create procedure usp_UpdateAuthor
	@AuthorID int,
	@FirstName nvarchar(20),
	@LastName nvarchar(50) = null,
	@Gender char(1),
	@BirthDate date = null,
	@NationalityID int = null,
	@CityID int = null,
	@Biography nvarchar(max) = null,
	@Comment nvarchar(max) = null
as
begin
	set nocount on;

	update Authors
	set FirstName = @FirstName,
		LastName = @LastName,
		Gender = @Gender,
		BirthDate = @BirthDate,
		NationalityID = @NationalityID,
		CityID = @CityID,
		Biography = @Biography,
		Comment = @Comment,
		UpdateDate = GETDATE()
	where AuthorID = @AuthorID

	return 0;
end