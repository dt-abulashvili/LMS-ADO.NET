namespace Library.DTO.Shared
{
    public class CityDto
    {
        public int CityID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CountryID { get; set; }
        public string CountryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
