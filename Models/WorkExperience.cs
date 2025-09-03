namespace JobAppApi.Models
{
    public class WorkExperience
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string[] Skills { get; set; } = Array.Empty<string>();
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string[] Technologies { get; set; } = Array.Empty<string>();
    }
}