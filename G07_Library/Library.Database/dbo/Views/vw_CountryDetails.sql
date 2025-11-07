create view vw_CountryDetails
as
select c.CountryID, c.Name, c.Description
from Countries c
where IsActive = 1