create view vw_CityDetails
as
select ci.CityID, ci.Name, ci.CountryID, c.Name as CountryName, ci.Description, ci.IsActive, ci.CreateDate, ci.UpdateDate
from Cities ci
	inner join Countries c on ci.CountryID = c.CountryID
where ci.IsActive = 1 and c.IsActive = 1