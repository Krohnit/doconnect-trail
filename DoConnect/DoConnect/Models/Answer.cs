using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoConnect.Models
{
    public class Answer
    {
        [Key]
        public int AnswerId { get; set; }

        [Required]
        [ForeignKey("Question")]
        public int QuestionId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // "Pending", "Approved", "Rejected"

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? ApprovedDate { get; set; }

        public int? ApprovedByUserId { get; set; }

        public int LikeCount { get; set; } = 0;

        public bool IsAccepted { get; set; } = false; // Best answer flag

        // Navigation properties
        public virtual Question Question { get; set; } = null!;
        public virtual User User { get; set; } = null!;
        public virtual User? ApprovedByUser { get; set; }
        public virtual ICollection<AnswerImage> Images { get; set; } = new List<AnswerImage>();
        public virtual ICollection<AnswerLike> Likes { get; set; } = new List<AnswerLike>();
    }
}
