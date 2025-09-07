using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoConnect.Models
{
    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        [Required]
        [ForeignKey("SenderUser")]
        public int SenderId { get; set; }

        [Required]
        [ForeignKey("ReceiverUser")]
        public int ReceiverId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        [ForeignKey("SenderId")]
        public virtual User SenderUser { get; set; } = null!;

        [ForeignKey("ReceiverId")]
        public virtual User ReceiverUser { get; set; } = null!;
    }
}
