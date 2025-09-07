using System.ComponentModel.DataAnnotations;

namespace DoConnect.DTOs
{
    public class CreateAnswerDto
    {
        [Required]
        public int QuestionId { get; set; }

        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;

        public List<IFormFile>? Images { get; set; }
    }
}
