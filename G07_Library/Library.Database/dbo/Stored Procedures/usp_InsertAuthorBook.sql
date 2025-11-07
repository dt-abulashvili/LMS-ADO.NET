create procedure usp_InsertAuthorBook
	@AuthorID int,
	@BookID int
as
begin
	set nocount on;

	insert into AuthorBooks (AuthorID, BookID)
	values (@AuthorID, @BookID)

	return 0;
end