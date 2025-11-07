create procedure usp_SearchCustomer
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_CustomerDetails
	where Name like '%' + @SearchTerm + '%'
	   or Email like '%' + @SearchTerm + '%'
	   or Phone like '%' + @SearchTerm + '%'
	   or PIN like '%' + @SearchTerm + '%'
	   or AddressLine1 like '%' + @SearchTerm + '%'
	   or AddressLine2 like '%' + @SearchTerm + '%'
	   or ZipCode like '%' + @SearchTerm + '%'
	   or City like '%' + @SearchTerm + '%'
	   or Country like '%' + @SearchTerm + '%'
	   or RegistrationDate like '%' + @SearchTerm + '%'
	   or DurationType like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end