create procedure usp_SearchBorrowings
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_BorrowingDetails
	where FirstName like '%' + @SearchTerm + '%'
	   or LastName like '%' + @SearchTerm + '%'
	   or DurationType like '%' + @SearchTerm + '%'
	   or BorrowDate like '%' + @SearchTerm + '%'
	   or DueDate like '%' + @SearchTerm + '%'
	   or ReturnDate like '%' + @SearchTerm + '%'
	order by FirstName, LastName;

	return 0;
end