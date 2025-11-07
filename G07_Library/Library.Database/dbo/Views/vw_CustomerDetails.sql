create view vw_CustomerDetails
as
select cu.CustomerID, CONCAT(cu.FirstName, ' ', cu.LastName) as Name, cu.Email, cu.Phone, cu.PIN,
	   cu.AddressLine1, cu.AddressLine2, cu.ZipCode,
	   ci.Name as City, co.Name as Country,
	   cu.RegistrationDate, s.DurationType, s.StartDate, s.EndDate
from Customers cu
inner join Cities ci on cu.CityID = ci.CityID
inner join Countries co on ci.CountryID = co.CountryID
inner join Subscriptions s on cu.CustomerID = s.CustomerID
where cu.IsActive = 1 and ci.IsActive = 1 and co.IsActive = 1