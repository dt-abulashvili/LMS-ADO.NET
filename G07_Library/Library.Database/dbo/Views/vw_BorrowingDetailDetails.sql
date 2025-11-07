create view vw_BorrowingDetailDetails
as
select bd.BookID, b.Title as BookTitle,
	   bd.BorrowingID, 
	   CONCAT(cu.FirstName, ' ', cu.LastName) as CustomerName,
	   bd.Quantity, bd.UnitPrice, bd.IsIncludedInSubscription
from BorrowingsDetails bd
inner join Books b on bd.BookID = b.BookID
inner join Borrowings br on bd.BorrowingID = br.BorrowingID
inner join Customers cu on br.CustomerID = cu.CustomerID
where b.IsActive = 1 and cu.IsActive = 1 and br.IsCancelled = 0