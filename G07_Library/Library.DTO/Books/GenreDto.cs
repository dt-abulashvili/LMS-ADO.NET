namespace Library.DTO.Books
{
    public class GenreDto
    {
        public int GenreID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentID { get; set; }
        public string? ParentName { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsForKids { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
