create procedure usp_DeleteGenreBook
	@GenreID int,
	@BookID int
as
begin
	set nocount on;
	
	delete from GenreBook
	where GenreID = @GenreID and BookID = @BookID

	return 0;
end