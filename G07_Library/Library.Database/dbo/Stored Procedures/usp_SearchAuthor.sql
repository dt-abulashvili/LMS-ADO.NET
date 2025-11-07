create procedure usp_SearchAuthor
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_AuthorDetails
	where Name like '%' + @SearchTerm + '%'
	   or Gender like '%' + @SearchTerm + '%'
	   or Biography like '%' + @SearchTerm + '%'
	   or Comment like '%' + @SearchTerm + '%'
	   or Nationality like '%' + @SearchTerm + '%'
	   or City like '%' + @SearchTerm + '%'
	   or Country like '%' + @SearchTerm + '%'
	   or BirthDate like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end