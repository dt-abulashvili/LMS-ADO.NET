create procedure usp_InsertGenreBook
	@GenreID int,
	@BookID int
as
begin
	set nocount on;
	
	insert into GenreBook (GenreID, BookID)
	values (@GenreID, @BookID)

	return 0;
end