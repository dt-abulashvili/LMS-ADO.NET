create view vw_PublisherDetails
as
select p.PublisherID, p.Name, p.Email, p.Phone, p.Website,
	   p.AddressLine1, p.AddressLine2, p.ZipCode,
	   c.Name as City, co.Name as Country
from Publishers p
	inner join Cities c on p.CityID = c.CityID
	inner join Countries co on c.CountryID = co.CountryID
where p.IsActive = 1 and c.IsActive = 1 and co.IsActive = 1