namespace DoConnect.DTOs
{
    public class QuestionDto
    {
        public int QuestionId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Topic { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int ViewCount { get; set; }
        public int LikeCount { get; set; }
        public int AnswerCount { get; set; }
        public List<string> ImagePaths { get; set; } = new List<string>();
        public bool IsLikedByCurrentUser { get; set; }
    }
}
