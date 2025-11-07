namespace Library.DTO.Borrowing
{
    public class BorrowingDto
    {
        public int BorrowingId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int? SubscriptionID { get; set; }
        public byte SubscriptionType { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime DueDate { get; set; }   
        public DateTime? ReturnedDate { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        public List<BorrowingDetailDto> BorrowingDetails { get; set; } = new();
    }
}
