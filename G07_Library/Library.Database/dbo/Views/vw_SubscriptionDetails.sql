create view vw_SubscriptionDetails
as
select s.SubscriptionID, 
	   CONCAT(cu.FirstName, ' ', cu.LastName) as CustomerName,
	   s.DurationType, s.StartDate, s.EndDate, s.Price
from Subscriptions s
inner join Customers cu on s.CustomerID = cu.CustomerID
where s.IsActive = 1 and cu.IsActive = 1