create view vw_GenreDetails
as
select g.GenreID, g.Name, 
	   p.Name as ParentGenre,
	   g.Description, g.IsForKids
from Genres g
	left join Genres p on g.ParentID = p.GenreID
where g.IsActive = 1 and (p.IsActive = 1 or p.GenreID is null)