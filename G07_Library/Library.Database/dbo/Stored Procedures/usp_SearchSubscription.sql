create procedure usp_SearchSubscription
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_SubscriptionDetails
	where CustomerName like '%' + @SearchTerm + '%'
	   or DurationType like '%' + @SearchTerm + '%'
	   or StartDate like '%' + @SearchTerm + '%'
	   or EndDate like '%' + @SearchTerm + '%'
	   or Price like '%' + @SearchTerm + '%'
	order by CustomerName;

	return 0;
end