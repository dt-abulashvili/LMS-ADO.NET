using Library.DTO.People;

namespace Library.DTO.Books
{
    public class BookDto
    {
        public int BookID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Annotation { get; set; }
        public int? PublisherID { get; set; }
        public string? PublisherName { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public byte Condition { get; set; }
        public string? Comment { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        public List<AuthorDto> Authors { get; set; } = new();
        public List<GenreDto> Genres { get; set; } = new();
    }
}
