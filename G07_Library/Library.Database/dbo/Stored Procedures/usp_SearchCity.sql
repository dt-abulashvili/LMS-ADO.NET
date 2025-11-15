create procedure usp_SearchCity
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_CityDetails
	where Name like '%' + @SearchTerm + '%'
	   or Description like '%' + @SearchTerm + '%'
	   or CountryName like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end