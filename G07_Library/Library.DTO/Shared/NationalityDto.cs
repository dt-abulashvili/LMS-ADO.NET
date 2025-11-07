namespace Library.DTO.Shared
{
    public class NationalityDto
    {
        public int NationalityID { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
