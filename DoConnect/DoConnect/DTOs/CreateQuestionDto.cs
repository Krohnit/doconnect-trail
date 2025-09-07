using System.ComponentModel.DataAnnotations;

namespace DoConnect.DTOs
{
    public class CreateQuestionDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Topic { get; set; }

        public List<IFormFile>? Images { get; set; }
    }
}
