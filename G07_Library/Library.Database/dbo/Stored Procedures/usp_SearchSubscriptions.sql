create procedure usp_SearchSubscriptions
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_SubscriptionDetails
	where FirstName like '%' + @SearchTerm + '%'
	   or LastName like '%' + @SearchTerm + '%'
	   or DurationType like '%' + @SearchTerm + '%'
	   or StartDate like '%' + @SearchTerm + '%'
	   or EndDate like '%' + @SearchTerm + '%'
	   or Price like '%' + @SearchTerm + '%'
	order by FirstName, LastName;

	return 0;
end