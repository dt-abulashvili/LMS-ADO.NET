create procedure usp_SearchBorrowingDetails
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_BorrowingDetailDetails
	where Quantity like '%' + @SearchTerm + '%'
	   or UnitPrice like '%' + @SearchTerm + '%'

	return 0;
end