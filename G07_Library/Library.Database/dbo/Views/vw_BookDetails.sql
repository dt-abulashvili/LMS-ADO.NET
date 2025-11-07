create view vw_BookDetails
as
select 
    b.BookID, b.Title,
    STRING_AGG(a.FirstName + ' ' + a.LastName, ', ') as Authors,
    b.Annotation, p.Name as Publisher,
    STRING_AGG(g.Name, ', ') as Genres,
    b.ISBN, b.PublishedYear, b.Condition, b.Comment
from Books b
    inner join Publishers p on b.PublisherID = p.PublisherID
    inner join AuthorBooks ab on b.BookID = ab.BookID
    inner join Authors a on a.AuthorID = ab.AuthorID
    inner join GenreBook gb on gb.BookID = b.BookID
    inner join Genres g on g.GenreID = gb.GenreID
where b.IsActive = 1
group by b.BookID, b.Title, b.Annotation, p.Name, 
		 b.ISBN, b.PublishedYear, b.Condition, b.Comment;