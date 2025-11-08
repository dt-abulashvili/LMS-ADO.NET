create view vw_SubscriptionDetails
as
select s.SubscriptionID, 
	   cu.FirstName, cu.LastName,
	   s.DurationType, s.StartDate, s.EndDate, s.Price
from Subscriptions s
	inner join Customers cu on s.CustomerID = cu.CustomerID
where s.IsActive = 1 and cu.IsActive = 1