create procedure usp_DeleteAuthorBook
	@AuthorID int,
	@BookID int
as
begin
	set nocount on;

	delete from AuthorBooks
	where AuthorID = @AuthorID and BookID = @BookID

	return 0;
end