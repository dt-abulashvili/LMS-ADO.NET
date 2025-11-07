create procedure usp_SearchBorrowing
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_BorrowingDetails
	where CustomerName like '%' + @SearchTerm + '%'
	   or DurationType like '%' + @SearchTerm + '%'
	   or BorrowDate like '%' + @SearchTerm + '%'
	   or DueDate like '%' + @SearchTerm + '%'
	   or ReturnDate like '%' + @SearchTerm + '%'
	order by CustomerName;

	return 0;
end