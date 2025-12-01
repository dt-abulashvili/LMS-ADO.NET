create view vw_CustomerDetails
as
select cu.CustomerID, cu.FirstName, cu.LastName, cu.Email, cu.Phone, cu.PIN,
	   cu.AddressLine1, cu.AddressLine2, cu.ZipCode, cu.CityID, cu.RegistrationDate
from Customers cu
where cu.IsActive = 1