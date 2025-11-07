create procedure usp_SearchBorrowingDetail
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_BorrowingDetailDetails
	where BookTitle like '%' + @SearchTerm + '%'
	   or CustomerName like '%' + @SearchTerm + '%'
	   or Quantity like '%' + @SearchTerm + '%'
	   or UnitPrice like '%' + @SearchTerm + '%'
	order by CustomerName;

	return 0;
end