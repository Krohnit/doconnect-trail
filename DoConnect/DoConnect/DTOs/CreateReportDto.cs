using System.ComponentModel.DataAnnotations;

namespace DoConnect.DTOs
{
    public class CreateReportDto
    {
        [Required]
        public int ReportedUserId { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }
    }
}
