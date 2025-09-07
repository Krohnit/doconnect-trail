using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoConnect.Models
{
    public class AnswerLike
    {
        [Key]
        public int LikeId { get; set; }

        [Required]
        [ForeignKey("Answer")]
        public int AnswerId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        public DateTime LikedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Answer Answer { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
