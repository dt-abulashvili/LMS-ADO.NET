namespace Library.DTO.People
{
    public class AuthorDto
    {
        public int AuthorID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } 
        public char Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? NationalityID { get; set; }
        public string? NationalityName { get; set; }  
        public int? CityID { get; set; }
        public string? CityName { get; set; }
        public string? Biography { get; set; }
        public string? Comment { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
