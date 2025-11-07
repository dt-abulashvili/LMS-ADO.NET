namespace Library.DTO.Borrowing
{
    public class BorrowingDetailDto
    {
        public int BookID { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public int BorrowingID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public bool IsIncludedInSubscription { get; set; }
    }
}
