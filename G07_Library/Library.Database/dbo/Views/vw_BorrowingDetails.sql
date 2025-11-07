create view vw_BorrowingDetails
as
select b.BorrowingID,
	   CONCAT(cu.FirstName, ' ', cu.LastName) as CustomerName,
	   s.DurationType,
	   b.BorrowDate, b.DueDate, b.ReturnDate, b.IsCancelled
from Borrowings b
inner join Customers cu on b.CustomerID = cu.CustomerID
inner join Subscriptions s on b.SubscriptionID = s.SubscriptionID
where b.IsCancelled = 0 and cu.IsActive = 1