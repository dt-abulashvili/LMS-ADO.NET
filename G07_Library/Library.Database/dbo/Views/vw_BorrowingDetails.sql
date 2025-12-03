create view vw_BorrowingDetails
as
select b.BorrowingID, b.BorrowDate, b.DueDate, b.ReturnDate, b.IsCancelled
from Borrowings b
where b.IsCancelled = 0