create procedure usp_InsertAuthor
	@FirstName nvarchar(20),
	@LastName nvarchar(50) = null,
	@Gender char(1),
	@BirthDate date = null,
	@NationalityID int = null,
	@CityID int = null,
	@Biography nvarchar(max) = null,
	@Comment nvarchar(max) = null,
	@AuthorID int output
as
begin
	set nocount on;

	declare @Hash varbinary(64);

    set @Hash = HASHBYTES('SHA2_256',
        CONCAT_WS('|', @FirstName, @LastName, @Gender, @BirthDate, @NationalityID, @CityID, @Biography, @Comment)
    );

	insert into Authors (FirstName, LastName, Gender, BirthDate, NationalityID, CityID, Biography, Comment, RowHash)
	values (@FirstName, @LastName, @Gender, @BirthDate, @NationalityID, @CityID, @Biography, @Comment, @Hash)

	set @AuthorID = SCOPE_IDENTITY();
	
	return 0;
end