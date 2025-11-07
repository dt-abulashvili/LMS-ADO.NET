create view vw_AuthorDetails
as
select a.AuthorID, CONCAT(a.FirstName, ' ', a.LastName) as Name, a.Gender,
	   a.BirthDate, n.Name as Nationality, c.Name as City, co.Name as Country, 
	   a.Biography, a.Comment
from Authors a
inner join Nationalities n on a.NationalityID = n.NationalityID
inner join Cities c on a.CityID = c.CityID
inner join Countries co on c.CountryID = co.CountryID
where a.IsActive = 1 and n.IsActive = 1 and c.IsActive = 1 and co.IsActive = 1