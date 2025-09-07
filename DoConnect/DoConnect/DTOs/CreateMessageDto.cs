using System.ComponentModel.DataAnnotations;

namespace DoConnect.DTOs
{
    public class CreateMessageDto
    {
        [Required]
        public int ReceiverId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;
    }
}
