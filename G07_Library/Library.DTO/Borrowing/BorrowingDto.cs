using Library.DTO.Attributes;

namespace Library.DTO.Borrowing;

public class BorrowingDto
{
    [IgnoreForInsert]
    public int BorrowingId { get; set; }
    public int CustomerId { get; set; }
    public int? SubscriptionID { get; set; }
    public DateTime BorrowedDate { get; set; }
    public DateTime DueDate { get; set; }   
    public DateTime? ReturnedDate { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public bool IsCancelled { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime CreateDate { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime? UpdateDate { get; set; }
}
