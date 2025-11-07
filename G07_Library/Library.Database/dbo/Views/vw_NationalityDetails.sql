create view vw_NationalityDetails
as
select NationalityID, Name
from Nationalities
where IsActive = 1