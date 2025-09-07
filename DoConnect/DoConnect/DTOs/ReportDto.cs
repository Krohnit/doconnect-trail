namespace DoConnect.DTOs
{
    public class ReportDto
    {
        public int ReportId { get; set; }
        public int ReportedUserId { get; set; }
        public string ReportedUsername { get; set; } = string.Empty;
        public int ReportingUserId { get; set; }
        public string ReportingUsername { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? ReviewedDate { get; set; }
    }
}
