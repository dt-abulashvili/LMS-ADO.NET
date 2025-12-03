create view vw_PublisherDetails
as
select p.PublisherID, p.Name, p.Email, p.Phone, p.Website,
	   p.AddressLine1, p.AddressLine2, p.ZipCode, p.CityID
from Publishers p
where p.IsActive = 1