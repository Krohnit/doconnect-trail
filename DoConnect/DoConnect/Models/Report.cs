using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoConnect.Models
{
    public class Report
    {
        [Key]
        public int ReportId { get; set; }

        [Required]
        [ForeignKey("ReportedUser")]
        public int ReportedUserId { get; set; }

        [Required]
        [ForeignKey("ReportingUser")]
        public int ReportingUserId { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // "Pending", "Reviewed", "Resolved"

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? ReviewedDate { get; set; }

        public int? ReviewedByUserId { get; set; }

        // Navigation properties
        [ForeignKey("ReportedUserId")]
        public virtual User ReportedUser { get; set; } = null!;

        [ForeignKey("ReportingUserId")]
        public virtual User ReportingUser { get; set; } = null!;

        [ForeignKey("ReviewedByUserId")]
        public virtual User? ReviewedByUser { get; set; }
    }
}
