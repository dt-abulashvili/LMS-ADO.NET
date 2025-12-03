create view vw_BorrowingDetails
as
select b.BorrowingID, b.BorrowDate, b.DueDate, b.ReturnDate, b.IsCancelled, b.CustomerID, b.SubscriptionID
from Borrowings b
where b.IsCancelled = 0