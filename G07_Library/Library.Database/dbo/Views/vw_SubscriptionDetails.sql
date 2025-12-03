create view vw_SubscriptionDetails
as
select s.SubscriptionID, s.DurationType, s.StartDate, s.EndDate, s.Price, s.CustomerID
from Subscriptions s
where s.IsActive = 1