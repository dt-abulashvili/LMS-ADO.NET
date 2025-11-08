create procedure usp_SearchBorrowingDetail
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_BorrowingDetailDetails
	where BookTitle like '%' + @SearchTerm + '%'
	   or FirstName like '%' + @SearchTerm + '%'
	   or LastName like '%' + @SearchTerm + '%'
	   or Quantity like '%' + @SearchTerm + '%'
	   or UnitPrice like '%' + @SearchTerm + '%'
	order by FirstName, LastName;

	return 0;
end